using System.Buffers;
using AvxUInt;
using static AvxUIntMulSandbox.LimbArithmetic;

namespace AvxUIntMulSandbox {
    // Sandbox instances reuse their own work buffers. The API variant rents scratch per call.
    internal sealed class KaratsubaMultiplier {
        private readonly int cutoff;
        private readonly BlockedAvx2Multiplier? blockedLeaf;
        private readonly int blockWidthPercent;
        private readonly bool usePooledScratch;
        private uint[] scratch = [], leafLeft = [], leafRight = [], leafProduct = [];

        internal KaratsubaMultiplier(int cutoff, BlockedAvx2Multiplier? blockedLeaf = null,
            int blockWidthPercent = 100, bool usePooledScratch = false) {
            ArgumentOutOfRangeException.ThrowIfLessThan(cutoff, 2);
            ArgumentOutOfRangeException.ThrowIfLessThan(blockWidthPercent, 75);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(blockWidthPercent, 125);
            if (usePooledScratch && blockedLeaf is null) {
                throw new ArgumentNullException(nameof(blockedLeaf));
            }
            this.cutoff = cutoff;
            this.blockedLeaf = blockedLeaf;
            this.blockWidthPercent = blockWidthPercent;
            this.usePooledScratch = usePooledScratch;
        }

        internal void Multiply(uint[] destination, uint[] left, uint[] right) {
            int leftLength = (int)UIntUtil.Digits(left);
            int rightLength = (int)UIntUtil.Digits(right);
            int shorter = Math.Min(leftLength, rightLength);
            if (shorter == 0) {
                return;
            }

            int fullWidth = checked(leftLength + rightLength);
            if (destination.Length < fullWidth - 1) {
                throw new OverflowException();
            }
            ReadOnlySpan<uint> leftDigits = left.AsSpan(0, leftLength), rightDigits = right.AsSpan(0, rightLength);
            if ((blockedLeaf is null && shorter < cutoff) ||
                (usePooledScratch && (shorter < 16 || HasManyZeros(leftDigits) || HasManyZeros(rightDigits)))) {
                UIntUtil.Fma(destination, left, right);
                return;
            }
            if (shorter < cutoff) {
                AddBlockedProduct(destination, leftDigits, rightDigits);
                return;
            }

            bool checkTopLimb = destination.Length < fullWidth;
            int workLength = RequiredScratch(Math.Max(leftLength, rightLength), shorter);
            int productBufferLength = checkTopLimb ? fullWidth : 0;
            int capacity = checked(workLength + productBufferLength);
            uint[] work;
            if (usePooledScratch) {
                work = ArrayPool<uint>.Shared.Rent(capacity);
            }
            else {
                EnsureCapacity(ref scratch, capacity);
                work = scratch;
            }

            try {
                Span<uint> product = checkTopLimb ? work.AsSpan(0, fullWidth) : destination.AsSpan(0, fullWidth);
                WriteProduct(product, leftDigits, rightDigits, work.AsSpan(productBufferLength, workLength));

                if (checkTopLimb) {
                    if (product[^1] != 0) {
                        throw new OverflowException();
                    }
                    product[..^1].CopyTo(destination);
                }
            }
            finally {
                if (usePooledScratch) {
                    ArrayPool<uint>.Shared.Return(work);
                }
            }
        }

        private int RequiredScratch(int longer, int shorter) {
            int length = 0;
            if (HalfRoundedUp(longer) >= shorter) {
                int blockLength = UnbalancedBlockLength(longer, shorter);
                length = checked(blockLength + shorter);
                longer = Math.Max(blockLength, shorter);
            }

            // In a node of length n each child is at most ceil(n / 2).
            // Equal-sized children bound scratch use for uneven children as well.
            while (longer >= cutoff) {
                longer = HalfRoundedUp(longer);
                length = checked(length + 4 * longer + 1);
            }
            return length;
        }

        private void WriteProduct(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right, Span<uint> work) {
            left = Trim(left);
            right = Trim(right);
            if (left.Length < right.Length) {
                ReadOnlySpan<uint> shorter = left;
                left = right;
                right = shorter;
            }
            if (right.IsEmpty) {
                destination.Clear();
                return;
            }

            int width = left.Length + right.Length;
            destination[width..].Clear();
            destination = destination[..width];
            if (right.Length < cutoff) {
                WriteLeaf(destination, left, right);
                return;
            }
            int split = HalfRoundedUp(left.Length);
            if (split >= right.Length) {
                WriteUnbalanced(destination, left, right, work);
                return;
            }

            Span<uint> middle = work[..(2 * split + 1)];
            Span<uint> differenceProduct = work.Slice(middle.Length, 2 * split);
            Span<uint> childWork = work[(middle.Length + differenceProduct.Length)..];
            Span<uint> lowProduct = destination[..(2 * split)];
            Span<uint> highProduct = destination[(2 * split)..];
            ReadOnlySpan<uint> leftLow = left[..split], leftHigh = left[split..];
            ReadOnlySpan<uint> rightLow = right[..split], rightHigh = right[split..];

            WriteProduct(lowProduct, leftLow, rightLow, childWork);
            WriteProduct(highProduct, leftHigh, rightHigh, childWork);

            Span<uint> leftDifference = middle[..split], rightDifference = middle.Slice(split, split);
            int sign = WriteAbsoluteDifference(leftDifference, leftHigh, leftLow) *
                WriteAbsoluteDifference(rightDifference, rightHigh, rightLow);
            if (sign != 0) {
                WriteProduct(differenceProduct, leftDifference, rightDifference, childWork);
            }

            // Reuse the differences as storage for z0 + z2 - (x1 - x0)(y1 - y0).
            lowProduct.CopyTo(middle);
            middle[^1] = 0;
            Add(middle, highProduct);
            if (sign > 0) {
                Subtract(middle, differenceProduct);
            }
            else if (sign < 0) {
                Add(middle, differenceProduct);
            }
            Add(destination[split..], Trim(middle));
        }

        private void WriteUnbalanced(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right, Span<uint> work) {
            int blockLength = UnbalancedBlockLength(left.Length, right.Length);
            Span<uint> partial = work[..(blockLength + right.Length)];
            Span<uint> childWork = work[partial.Length..];
            destination.Clear();

            for (int offset = 0; offset < left.Length;) {
                int count = Math.Min(blockLength, left.Length - offset);
                Span<uint> partialProduct = partial[..(count + right.Length)];
                WriteProduct(partialProduct, left.Slice(offset, count), right, childWork);
                Add(destination[offset..], partialProduct);
                offset += count;
            }
        }

        private void WriteLeaf(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right) {
            if (blockedLeaf is not null) {
                destination.Clear();
                blockedLeaf.AddProduct(destination, left, right);
                return;
            }

            // The existing kernel takes arrays. Reuse staging buffers for the slices.
            EnsureCapacity(ref leafLeft, left.Length);
            EnsureCapacity(ref leafRight, right.Length);
            EnsureCapacity(ref leafProduct, destination.Length);
            left.CopyTo(leafLeft);
            right.CopyTo(leafRight);
            leafLeft.AsSpan(left.Length).Clear();
            leafRight.AsSpan(right.Length).Clear();
            Array.Clear(leafProduct);
            UIntUtil.Fma(leafProduct, leafLeft, leafRight);
            leafProduct.AsSpan(0, destination.Length).CopyTo(destination);
        }

        private void AddBlockedProduct(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right) {
            if (left.Length >= right.Length) {
                blockedLeaf!.AddProduct(destination, left, right);
            }
            else {
                blockedLeaf!.AddProduct(destination, right, left);
            }
        }

        private static int HalfRoundedUp(int length) => length - length / 2;

        private int UnbalancedBlockLength(int longer, int shorter) {
            int desired = (int)((long)shorter * blockWidthPercent / 100);
            return Math.Min(HalfRoundedUp(longer), desired);
        }

        private static void EnsureCapacity(ref uint[] buffer, int length) {
            if (buffer.Length < length) {
                buffer = new uint[length];
            }
        }
    }
}
