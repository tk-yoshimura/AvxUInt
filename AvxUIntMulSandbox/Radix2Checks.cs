extern alias R2;

using System.Numerics;
using Radix2 = R2::AvxUInt;
using Radix2Avx2 = R2::AvxUIntR2.UIntUtil.Radix2Avx2;
using Radix2Multiplier = R2::AvxUIntR2.UIntUtil.Radix2Multiplier;
using N256 = R2::AvxUInt.Pow2.N256;
using N512 = R2::AvxUInt.Pow2.N512;
using N1024 = R2::AvxUInt.Pow2.N1024;
using static AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulSandbox {
    internal static class Radix2Checks {
        internal static void Verify() {
            int tiles = CheckTiles(Radix2Avx2.AddProduct);
            int splitTiles = CheckTiles(Radix2Avx2.AddProductByPowerOfTwoColumns);
            int windows = CheckAdjacentWindows();
            int products = CheckProducts();
            int unbalanced = CheckUnbalancedBlocks();
            int api = CheckApi();
            Console.WriteLine($"Passed {tiles} R2 tile checks, {splitTiles} power-of-two split checks, " +
                $"{windows} adjacent-window comparisons, {products} recursive product and overflow checks, " +
                $"{unbalanced} unbalanced block checks, and {api} public API checks.");
        }

        private delegate void AddTileProduct(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right);

        private static int CheckTiles(AddTileProduct addProduct) {
            int[] lengths = [1, 2, 4, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 95, 127, 128, 129, 255, 256, 257];
            Random random = new(Seed);
            int checks = 0;
            foreach (int longer in lengths) {
                foreach (int shorter in lengths.Where(length => length <= longer && length <= 129)) {
                    uint[] a = RandomLimbs(random, longer), b = RandomLimbs(random, shorter);
                    uint[] destination = new uint[longer + shorter + 1];
                    addProduct(destination, a, b);
                    BigInteger expected = ToBigInteger(a) * ToBigInteger(b);
                    if (ToBigInteger(destination) != expected) {
                        throw new InvalidOperationException($"{addProduct.Method.Name} differs from BigInteger for {longer}x{shorter}.");
                    }

                    Array.Fill(a, uint.MaxValue);
                    Array.Fill(b, uint.MaxValue);
                    Array.Fill(destination, uint.MaxValue, 0, destination.Length - 1);
                    destination[^1] = 0;
                    expected = ToBigInteger(destination) + ToBigInteger(a) * ToBigInteger(b);
                    addProduct(destination, a, b);
                    if (ToBigInteger(destination) != expected) {
                        throw new InvalidOperationException($"{addProduct.Method.Name} carry differs from BigInteger for {longer}x{shorter}.");
                    }
                    checks += 2;
                }
            }
            return checks;
        }

        private static int CheckAdjacentWindows() {
            Random random = new(Seed);
            int checks = 0;
            foreach (int columns in new[] { 8, 16, 32, 64, 128 }) {
                foreach (int rows in new[] { Radix2Avx2.VectorWidth, Radix2Avx2.Rows }) {
                    if (rows > columns) {
                        continue;
                    }

                    uint[] left = RandomLimbs(random, columns), right = RandomLimbs(random, rows);
                    CheckTile(left, right, accumulate: false);

                    Array.Fill(left, uint.MaxValue);
                    Array.Fill(right, uint.MaxValue);
                    CheckTile(left, right, accumulate: true);

                    Array.Clear(left);
                    for (int i = 1; i < left.Length; i += 2) {
                        left[i] = (uint)i;
                    }
                    CheckTile(left, right, accumulate: false);

                    Array.Clear(right);
                    CheckTile(left, right, accumulate: true);
                }
            }
            return checks;

            void CheckTile(uint[] left, uint[] right, bool accumulate) {
                uint[] padded = AdjacentWindowTile.PadColumns(left);
                uint[] destination = new uint[left.Length + right.Length + (accumulate ? 2 : 0)];
                if (accumulate) {
                    Array.Fill(destination, uint.MaxValue, 0, destination.Length - 1);
                }
                uint[] current = (uint[])destination.Clone();
                BigInteger expected = ToBigInteger(destination) + ToBigInteger(left) * ToBigInteger(right);
                Radix2Avx2.AddPowerOfTwoTile(current, padded, left.Length, right);
                AdjacentWindowTile.AddProduct(destination, padded, left.Length, right);
                if (ToBigInteger(current) != expected || ToBigInteger(destination) != expected) {
                    throw new InvalidOperationException($"Adjacent-window comparison differs from BigInteger for " +
                        $"{left.Length}x{right.Length}, accumulate={accumulate}.");
                }
                checks++;
            }
        }

        private static int CheckProducts() {
            (int Left, int Right)[] shapes = [
                (127, 127), (128, 128), (129, 129), (255, 128), (256, 256), (257, 129), (257, 257),
                (383, 191), (511, 128), (512, 256), (513, 257), (1025, 257), (2049, 2049),
            ];
            Random random = new(Seed);
            int checks = 0;
            foreach ((int left, int right) in shapes) {
                uint[] a = RandomLimbs(random, left), b = RandomLimbs(random, right);
                CheckShape();
                Array.Fill(a, uint.MaxValue);
                Array.Fill(b, uint.MaxValue);
                CheckShape();
                Array.Clear(a);
                Array.Clear(b);
                a[^1] = 1;
                b[^1] = 1;
                CheckShape();
                RandomLimbs(random, left / 2).CopyTo(a, 0);
                RandomLimbs(random, right / 2).CopyTo(b, 0);
                CheckShape();

                void CheckShape() {
                    BigInteger expected = ToBigInteger(a) * ToBigInteger(b);
                    checks += CheckProductWidths(a, b, expected, Radix2Multiplier.Multiply);
                }
            }
            return checks;
        }

        private static int CheckUnbalancedBlocks() {
            (int Left, int Right)[] shapes = [
                (254, 127), (255, 128), (256, 128), (257, 129), (508, 255), (509, 255), (510, 255), (511, 255),
                (512, 255), (768, 255), (1024, 255), (1024, 256), (1024, 257), (1025, 257), (2048, 511),
                (2048, 512), (2048, 513), (2300, 513), (1024, 1024),
            ];
            Random random = new(Seed);
            int checks = 0;
            foreach ((int leftWidth, int rightWidth) in shapes) {
                uint[] left = RandomLimbs(random, leftWidth), right = RandomLimbs(random, rightWidth);
                CheckShape();

                left[^1] = right[^1] = 1;
                CheckShape();

                Array.Fill(left, uint.MaxValue);
                Array.Fill(right, uint.MaxValue);
                CheckShape();

                Array.Clear(left, left.Length - 7, 7);
                Array.Clear(right, right.Length - 3, 3);
                Array.Clear(left, left.Length / 4, left.Length / 8);
                CheckShape();

                Array.Clear(right);
                CheckShape();

                void CheckShape() {
                    BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
                    checks += CheckProductWidths(left, right, expected, Radix2Multiplier.Multiply);
                    checks += CheckProductWidths(left, right, expected, ShortOperandBlock.Multiply);
                }
            }
            return checks;
        }

        private static int CheckProductWidths(uint[] left, uint[] right, BigInteger expected, Multiply multiply) {
            int fullWidth = left.Length + right.Length;
            foreach (int width in new[] { fullWidth, fullWidth - 1, fullWidth - 2 }) {
                CheckProduct(left, right, width, expected, multiply);
                CheckProduct(right, left, width, expected, multiply);
            }
            return 6;
        }

        private static void CheckProduct(uint[] left, uint[] right, int width, BigInteger expected, Multiply multiply) {
            uint[] a = (uint[])left.Clone(), b = (uint[])right.Clone();
            uint[] output = new uint[width];
            bool overflow = expected.GetBitLength() > 32L * width;
            try {
                multiply(output, a, b);
                if (overflow || ToBigInteger(output) != expected) {
                    throw new InvalidOperationException($"{multiply.Method.DeclaringType?.Name} product differs for " +
                        $"{left.Length}x{right.Length} into {width} limbs.");
                }
            }
            catch (OverflowException) when (overflow) {
            }
            if (!a.AsSpan().SequenceEqual(left) || !b.AsSpan().SequenceEqual(right)) {
                throw new InvalidOperationException("R2 multiplication changed its inputs.");
            }
        }

        private static int CheckApi() {
            const int parallelChecks = 24;
            const int scalarChecks = 3;
            uint[] halfMax = new uint[256], power = new uint[257];
            Array.Fill(halfMax, uint.MaxValue);
            power[^1] = power[0] = 1;
            int widthChecks = CheckWidth(halfMax, power);
            power[0] = 2;
            widthChecks += CheckWidth(halfMax, power);
            power[0] = 0;
            widthChecks += CheckWidth(power, power);

            (int Left, int Right)[] leafShapes = [
                (31, 31), (33, 33), (63, 17), (63, 63), (65, 65), (99, 33), (127, 64), (127, 127),
            ];
            Random leafRandom = new(Seed);
            foreach ((int left, int right) in leafShapes) {
                widthChecks += CheckWidth(RandomLimbs(leafRandom, left), RandomLimbs(leafRandom, right));
            }

            Parallel.For(0, parallelChecks, i => {
                Random random = new(Seed + i);
                uint[] a = RandomLimbs(random, 257 + i), b = RandomLimbs(random, i % 2 == 0 ? 256 : 129);
                Radix2.BigUInt<N512> left = new(a, offset: 0), right = new(b, offset: 0);
                BigInteger expanded = Radix2.BigUInt<N512>.Mul<N1024>(left, right);
                if (expanded != ToBigInteger(a) * ToBigInteger(b)) {
                    throw new InvalidOperationException($"R2 parallel product {i} differs from BigInteger.");
                }
            });

            Radix2.BigUInt<N256> scalar = new(123456789u);
            if ((BigInteger)(scalar * 0u) != 0 || (BigInteger)(scalar * (1ul << 42)) != ((BigInteger)123456789 << 42) ||
                (BigInteger)Radix2.BigUInt<N256>.Mul<N512>(scalar, ulong.MaxValue) != (BigInteger)123456789 * ulong.MaxValue) {
                throw new InvalidOperationException("R2 scalar multiplication differs from BigInteger.");
            }
            return widthChecks + parallelChecks + scalarChecks;
        }

        private static int CheckWidth(uint[] a, uint[] b) {
            Radix2.BigUInt<N512> left = new(a, offset: 0), right = new(b, offset: 0);
            BigInteger expected = ToBigInteger(a) * ToBigInteger(b);
            int fixedBits = Radix2.BigUInt<N512>.Bits;
            Verify(() => left * right, fixedBits);
            Verify(() => Radix2.BigUInt<N512>.Mul(left, right), fixedBits);
            Verify(() => Radix2.BigUInt<N512>.Mul<N512>(left, right), fixedBits);
            Verify(() => Radix2.BigUInt<N512>.Mul<N1024>(left, right), Radix2.BigUInt<N1024>.Bits);
            return 4;

            void Verify(Func<BigInteger> multiply, int bits) {
                bool overflow = expected.GetBitLength() > bits;
                try {
                    if (multiply() != expected || overflow) {
                        throw new InvalidOperationException($"R2 public API differs from BigInteger for {a.Length}x{b.Length} at {bits} bits.");
                    }
                }
                catch (OverflowException) when (overflow) {
                }
            }
        }
    }
}
