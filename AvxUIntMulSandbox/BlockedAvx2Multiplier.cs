using AvxUInt;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace AvxUIntMulSandbox {
    internal sealed class BlockedAvx2Multiplier {
        private readonly int columnsPerTile;
        private readonly int rowsPerTile;

        internal BlockedAvx2Multiplier(int columnsPerTile, int rowsPerTile) {
            if (columnsPerTile < 8 || columnsPerTile > 128 || columnsPerTile % 8 != 0) {
                throw new ArgumentOutOfRangeException(nameof(columnsPerTile));
            }
            ArgumentOutOfRangeException.ThrowIfLessThan(rowsPerTile, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(rowsPerTile, 16);
            this.columnsPerTile = columnsPerTile;
            this.rowsPerTile = rowsPerTile;
        }

        internal void Multiply(uint[] destination, uint[] left, uint[] right) {
            int leftLength = (int)UIntUtil.Digits(left);
            int rightLength = (int)UIntUtil.Digits(right);
            if (leftLength == 0 || rightLength == 0) {
                return;
            }
            if ((long)leftLength + rightLength - 1 > destination.Length) {
                throw new OverflowException();
            }
            if (leftLength >= rightLength) {
                AddProduct(destination, left.AsSpan(0, leftLength), right.AsSpan(0, rightLength));
            }
            else {
                AddProduct(destination, right.AsSpan(0, rightLength), left.AsSpan(0, leftLength));
            }
        }

        // Both inputs have positive length. The longer one is scanned in vector-sized runs.
        internal void AddProduct(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right) {
            int columns = Math.Min(columnsPerTile, left.Length);
            int rows = Math.Min(rowsPerTile, right.Length);
            int capacity = columns + rows - 1;
            Span<ulong> storage = stackalloc ulong[2 * capacity];

            for (int row = 0; row < right.Length;) {
                int rowCount = Math.Min(rows, right.Length - row);
                ReadOnlySpan<uint> factors = right.Slice(row, rowCount);
                if (factors.ContainsAnyExcept(0u)) {
                    for (int column = 0; column < left.Length;) {
                        int columnCount = Math.Min(columns, left.Length - column);
                        int count = columnCount + rowCount - 1;
                        Span<ulong> low = storage[..count], high = storage.Slice(capacity, count);
                        low.Clear();
                        high.Clear();
                        ReadOnlySpan<uint> terms = left.Slice(column, columnCount);

                        for (int j = 0; j < factors.Length; j++) {
                            uint factor = factors[j];
                            if (factor != 0) {
                                Accumulate(terms, factor, low[j..], high[j..]);
                            }
                        }
                        NormalizeAndAdd(destination[(row + column)..], low, high);
                        column += columnCount;
                    }
                }
                row += rowCount;
            }
        }

        private static unsafe void Accumulate(ReadOnlySpan<uint> terms, uint factor, Span<ulong> low, Span<ulong> high) {
            Vector256<uint> factors = Vector256.Create((ulong)factor).AsUInt32();
            Vector256<ulong> mask = Vector256.Create((ulong)uint.MaxValue);
            int i = 0;
            fixed (uint* source = terms)
            fixed (ulong* lower = low, upper = high) {
                for (; i <= terms.Length - 8; i += 8) {
                    Vector256<uint> values = Avx.LoadVector256(source + i);
                    Vector256<ulong> even = Avx2.Multiply(values, factors);
                    Vector256<ulong> odd = Avx2.Multiply(
                        Avx2.ShiftRightLogical(values.AsUInt64(), 32).AsUInt32(), factors);
                    Vector256<ulong> interleavedLow = Avx2.UnpackLow(even, odd);
                    Vector256<ulong> interleavedHigh = Avx2.UnpackHigh(even, odd);
                    Vector256<ulong> first = Avx2.Permute2x128(interleavedLow, interleavedHigh, 0x20);
                    Vector256<ulong> second = Avx2.Permute2x128(interleavedLow, interleavedHigh, 0x31);

                    Avx.Store(lower + i, Avx2.Add(Avx.LoadVector256(lower + i), Avx2.And(first, mask)));
                    Avx.Store(lower + i + 4, Avx2.Add(Avx.LoadVector256(lower + i + 4), Avx2.And(second, mask)));
                    Avx.Store(upper + i, Avx2.Add(Avx.LoadVector256(upper + i), Avx2.ShiftRightLogical(first, 32)));
                    Avx.Store(upper + i + 4, Avx2.Add(Avx.LoadVector256(upper + i + 4), Avx2.ShiftRightLogical(second, 32)));
                }
            }
            for (; i < terms.Length; i++) {
                ulong product = (ulong)terms[i] * factor;
                low[i] += unchecked((uint)product);
                high[i] += product >> 32;
            }
        }

        private static void NormalizeAndAdd(Span<uint> destination, ReadOnlySpan<ulong> low, ReadOnlySpan<ulong> high) {
            // At most 16 products enter any column. Keeping their halves separate bounds
            // each 64-bit sum by (2 * 16 + 1) * 2^32, including the incoming carry.
            ulong previousHigh = 0, carry = 0;
            int i = 0;
            for (; i < low.Length; i++) {
                ulong sum = low[i] + previousHigh + destination[i] + carry;
                destination[i] = unchecked((uint)sum);
                carry = sum >> 32;
                previousHigh = high[i];
            }
            carry += previousHigh;
            for (; carry != 0 && i < destination.Length; i++) {
                ulong sum = destination[i] + carry;
                destination[i] = unchecked((uint)sum);
                carry = sum >> 32;
            }
            if (carry != 0) {
                throw new OverflowException();
            }
        }
    }
}
