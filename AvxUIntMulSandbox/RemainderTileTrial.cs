extern alias R2;

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using static R2::AvxUIntR2.UIntUtil.Radix2Avx2;

namespace AvxUIntMulSandbox {
    internal static class RemainderTileTrial {
        private const int MaxColumns = 128;

        internal readonly struct RoundedColumns { }
        internal readonly struct RoundedOutput { }
        internal readonly struct FixedLanes { }
        internal readonly struct ScalarTriangle { }
        internal readonly struct JoinedRows { }

        internal static void AddProduct<TTail>(Span<uint> destination, ReadOnlySpan<uint> longer,
            ReadOnlySpan<uint> shorter) where TTail : struct {
            int block = Math.Min(longer.Length, MaxColumns);
            Span<uint> padded = stackalloc uint[block + 2 * rows + vector_width];
            padded[..rows].Clear();

            for (int offset = 0; offset < longer.Length; offset += block) {
                int columns = Math.Min(block, longer.Length - offset);
                longer.Slice(offset, columns).CopyTo(padded[rows..]);
                padded[(rows + columns)..].Clear();
                AddColumnBlock<TTail>(destination[offset..], padded, columns, shorter);
            }
        }

        private static void AddColumnBlock<TTail>(Span<uint> destination, ReadOnlySpan<uint> padded,
            int columns, ReadOnlySpan<uint> shorter) where TTail : struct {
            int rounded = columns;
            if (typeof(TTail) == typeof(RoundedColumns)) {
                int powerOfTwo = (int)BitOperations.RoundUpToPowerOf2((uint)columns);
                if (powerOfTwo >= 16 && powerOfTwo - columns <= 4) {
                    rounded = powerOfTwo;
                }
            }

            for (int row = 0; row < shorter.Length;) {
                int remaining = shorter.Length - row;
                int count = typeof(TTail) == typeof(JoinedRows) && remaining < 2 * rows ? remaining : Math.Min(rows, remaining);
                ReadOnlySpan<uint> factors = shorter.Slice(row, count);
                if (factors.ContainsAnyExcept(0u)) {
                    if (typeof(TTail) == typeof(JoinedRows) && count > rows && (columns + count) % vector_width == 0) {
                        AddVectorTile(destination[row..], padded, columns, factors);
                    }
                    else if ((count == rows || count == vector_width) && BitOperations.IsPow2(rounded) &&
                        rounded >= vector_width && destination.Length - row >= rounded + count) {
                        AddVectorTile(destination[row..], padded, rounded, factors);
                    }
                    else {
                        int tileColumns = count == rows || count == vector_width ? rounded : columns;
                        AddRemainderTile<TTail>(destination[row..], padded, tileColumns, factors);
                    }
                }
                row += count;
            }
        }

        private static void AddRemainderTile<TTail>(Span<uint> destination, ReadOnlySpan<uint> padded, int columns,
            ReadOnlySpan<uint> factors) where TTail : struct {
            ulong high = 0, carry = 0;
            int width = columns + factors.Length;
            int end = Math.Min(width, destination.Length);
            int offset = 0;
            for (; offset <= end - vector_width; offset += vector_width) {
                ColumnSums sums = Accumulate(padded, columns, factors, offset);
                WriteEight(destination.Slice(offset, vector_width), sums, ref high, ref carry);
            }

            if (offset == width) {
                AddCarry(destination[width..], carry);
                return;
            }

            int count = width - offset;
            if (typeof(TTail) == typeof(ScalarTriangle) && count <= 4 && factors.Length >= count - 1) {
                AddScalarTriangle(destination[offset..], padded[..(rows + columns)], factors, count, high, carry);
                return;
            }

            ColumnSums tail = Accumulate(padded, columns, factors, offset);
            if (typeof(TTail) == typeof(FixedLanes) || typeof(TTail) == typeof(ScalarTriangle) || typeof(TTail) == typeof(JoinedRows)) {
                WriteFixedLanes(destination.Slice(offset, width - offset), tail, ref high, ref carry);
                AddCarry(destination[width..], carry);
            }
            else if (destination.Length - offset >= vector_width) {
                WriteEight(destination.Slice(offset, vector_width), tail, ref high, ref carry);
                AddCarry(destination[(offset + vector_width)..], carry);
            }
            else {
                // Use the same vector writer when the result ends inside this vector.
                Span<uint> scratch = stackalloc uint[vector_width];
                Span<uint> remaining = destination[offset..];
                remaining.CopyTo(scratch);
                scratch[remaining.Length..].Clear();
                WriteEight(scratch, tail, ref high, ref carry);
                scratch[..remaining.Length].CopyTo(remaining);
                if (carry != 0 || scratch[remaining.Length..].ContainsAnyExcept(0u)) {
                    throw new InvalidOperationException("Unexpected carry out of the full-width product.");
                }
            }
        }

        private static void AddScalarTriangle(Span<uint> destination, ReadOnlySpan<uint> paddedColumns,
            ReadOnlySpan<uint> factors, int count, ulong high, ulong carry) {
            // The last product limb only receives the high half of the preceding coefficient.
            if (count == 1) {
                AddCarry(destination, high + carry);
                return;
            }

            ulong a = paddedColumns[^1], b = factors[^1];
            int index = 0;
            if (count == 4) {
                ulong p = a * factors[^3], q = (ulong)paddedColumns[^2] * factors[^2], r = paddedColumns[^3] * b;
                WriteLimb(ref destination[index++], (ulong)(uint)p + (uint)q + (uint)r,
                    (p >> 32) + (q >> 32) + (r >> 32), ref high, ref carry);
            }
            if (count >= 3) {
                ulong p = a * factors[^2], q = paddedColumns[^2] * b;
                WriteLimb(ref destination[index++], (ulong)(uint)p + (uint)q,
                    (p >> 32) + (q >> 32), ref high, ref carry);
            }
            ulong product = a * b;
            WriteLimb(ref destination[index++], (uint)product, product >> 32, ref high, ref carry);
            AddCarry(destination[index..], high + carry);
        }

        // Keep the same coefficient bounds and AVX2 operations as the R2 tile.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ColumnSums Accumulate(ReadOnlySpan<uint> padded, int columns, ReadOnlySpan<uint> factors, int offset) {
            Vector256<ulong> evenLow = Vector256<ulong>.Zero, evenHigh = Vector256<ulong>.Zero;
            Vector256<ulong> oddLow = Vector256<ulong>.Zero, oddHigh = Vector256<ulong>.Zero;
            Vector256<ulong> mask = Vector256.Create((ulong)uint.MaxValue);
            ref uint source = ref MemoryMarshal.GetReference(padded);
            ref uint right = ref MemoryMarshal.GetReference(factors);
            int first = Math.Max(0, offset - columns + 1);
            int end = Math.Min(factors.Length, offset + vector_width);
            for (int j = first; j < end; j++) {
                Vector256<uint> values = Vector256.LoadUnsafe(ref source, (nuint)(rows + offset - j));
                Vector256<uint> factor = Vector256.Create(Unsafe.Add(ref right, j));
                Vector256<ulong> even = Avx2.Multiply(values, factor);
                Vector256<ulong> odd = Avx2.Multiply(Avx2.ShiftRightLogical(values.AsUInt64(), 32).AsUInt32(), factor);
                evenLow = Avx2.Add(evenLow, Avx2.And(even, mask));
                evenHigh = Avx2.Add(evenHigh, Avx2.ShiftRightLogical(even, 32));
                oddLow = Avx2.Add(oddLow, Avx2.And(odd, mask));
                oddHigh = Avx2.Add(oddHigh, Avx2.ShiftRightLogical(odd, 32));
            }
            return new ColumnSums(evenLow, evenHigh, oddLow, oddHigh);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void WriteFixedLanes(Span<uint> output, ColumnSums sums, ref ulong high, ref ulong carry) {
            ref uint first = ref MemoryMarshal.GetReference(output);
            WriteLimb(ref first, sums.even_low.GetElement(0), sums.even_high.GetElement(0), ref high, ref carry);
            if (output.Length == 1) return;
            WriteLimb(ref Unsafe.Add(ref first, 1), sums.odd_low.GetElement(0), sums.odd_high.GetElement(0), ref high, ref carry);
            if (output.Length == 2) return;
            WriteLimb(ref Unsafe.Add(ref first, 2), sums.even_low.GetElement(1), sums.even_high.GetElement(1), ref high, ref carry);
            if (output.Length == 3) return;
            WriteLimb(ref Unsafe.Add(ref first, 3), sums.odd_low.GetElement(1), sums.odd_high.GetElement(1), ref high, ref carry);
            if (output.Length == 4) return;
            WriteLimb(ref Unsafe.Add(ref first, 4), sums.even_low.GetElement(2), sums.even_high.GetElement(2), ref high, ref carry);
            if (output.Length == 5) return;
            WriteLimb(ref Unsafe.Add(ref first, 5), sums.odd_low.GetElement(2), sums.odd_high.GetElement(2), ref high, ref carry);
            if (output.Length == 6) return;
            WriteLimb(ref Unsafe.Add(ref first, 6), sums.even_low.GetElement(3), sums.even_high.GetElement(3), ref high, ref carry);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void WriteLimb(ref uint destination, ulong low, ulong high, ref ulong previousHigh, ref ulong carry) {
            ulong value = destination + low + previousHigh + carry;
            destination = unchecked((uint)value);
            carry = value >> 32;
            previousHigh = high;
        }
    }
}
