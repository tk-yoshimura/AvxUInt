extern alias R2;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using static R2::AvxUIntR2.UIntUtil.Radix2Avx2;
using Radix2Avx2 = R2::AvxUIntR2.UIntUtil.Radix2Avx2;

namespace AvxUIntMulSandbox {
    internal static class AdjacentWindowTile {
        internal static uint[] PadColumns(ReadOnlySpan<uint> columns) {
            uint[] padded = new uint[columns.Length + 2 * rows + vector_width];
            columns.CopyTo(padded.AsSpan(rows));
            return padded;
        }

        internal static void AddProduct(Span<uint> destination, ReadOnlySpan<uint> padded, int columns,
            ReadOnlySpan<uint> factors) {
            ulong high = 0, carry = 0;
            int width = columns + factors.Length;
            for (int offset = 0; offset < width; offset += vector_width) {
                ColumnSums sums = Accumulate(padded, columns, factors, offset);
                Radix2Avx2.WriteEight(destination.Slice(offset, vector_width), sums, ref high, ref carry);
            }
            Radix2Avx2.AddCarry(destination[width..], carry);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ColumnSums Accumulate(ReadOnlySpan<uint> padded, int columns, ReadOnlySpan<uint> factors, int offset) {
            Vector256<ulong> evenLow = Vector256<ulong>.Zero, evenHigh = Vector256<ulong>.Zero;
            Vector256<ulong> oddLow = Vector256<ulong>.Zero, oddHigh = Vector256<ulong>.Zero;
            Vector256<ulong> mask = Vector256.Create((ulong)uint.MaxValue);
            ref uint source = ref MemoryMarshal.GetReference(padded);
            ref uint right = ref MemoryMarshal.GetReference(factors);
            int first = Math.Max(0, offset - columns + 1);
            int end = Math.Min(factors.Length, offset + vector_width);
            Vector256<uint> oddValues = Vector256.LoadUnsafe(ref source, (nuint)(rows + offset - first + 1));
            for (int j = first; j < end; j++) {
                Vector256<uint> values = Vector256.LoadUnsafe(ref source, (nuint)(rows + offset - j));
                Vector256<uint> factor = Vector256.Create(Unsafe.Add(ref right, j));
                Vector256<ulong> even = Avx2.Multiply(values, factor);
                Vector256<ulong> odd = Avx2.Multiply(oddValues, factor);
                evenLow = Avx2.Add(evenLow, Avx2.And(even, mask));
                evenHigh = Avx2.Add(evenHigh, Avx2.ShiftRightLogical(even, 32));
                oddLow = Avx2.Add(oddLow, Avx2.And(odd, mask));
                oddHigh = Avx2.Add(oddHigh, Avx2.ShiftRightLogical(odd, 32));
                // The next window starts one limb earlier, so its odd lanes are these even lanes.
                oddValues = values;
            }
            return new ColumnSums(evenLow, evenHigh, oddLow, oddHigh);
        }
    }
}
