extern alias Sandbox;
extern alias R2;

using System.Numerics;
using Radix2 = R2::AvxUInt;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    internal static class Radix2Checks {
        internal static void Verify() {
            int tiles = CheckTiles();
            int products = CheckProducts();
            CheckApi();
            Console.WriteLine($"Passed {tiles} tile checks, {products} recursive product and overflow checks, and 36 public API checks.");
        }

        private static int CheckTiles() {
            int[] lengths = [1, 2, 4, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 95, 127, 128, 129, 255, 256, 257];
            Random random = new(Seed);
            int checks = 0;
            foreach (int longer in lengths) {
                foreach (int shorter in lengths.Where(length => length <= longer && length <= 65)) {
                    uint[] a = RandomLimbs(random, longer), b = RandomLimbs(random, shorter);
                    uint[] destination = new uint[longer + shorter + 1];
                    Radix2.Radix2Avx2.AddProduct(destination, a, b);
                    BigInteger expected = ToBigInteger(a) * ToBigInteger(b);
                    if (ToBigInteger(destination) != expected) {
                        throw new InvalidOperationException($"Tile {longer}x{shorter} differs from BigInteger.");
                    }

                    Array.Fill(a, uint.MaxValue);
                    Array.Fill(b, uint.MaxValue);
                    Array.Fill(destination, uint.MaxValue, 0, destination.Length - 1);
                    destination[^1] = 0;
                    expected = ToBigInteger(destination) + ToBigInteger(a) * ToBigInteger(b);
                    Radix2.Radix2Avx2.AddProduct(destination, a, b);
                    if (ToBigInteger(destination) != expected) {
                        throw new InvalidOperationException($"Accumulator carry differs from BigInteger for {longer}x{shorter}.");
                    }
                    checks += 2;
                }
            }
            return checks;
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
                    foreach (int width in new[] { left + right, left + right - 1, left + right - 2 }) {
                        CheckProduct(a, b, width, expected);
                        CheckProduct(b, a, width, expected);
                        checks += 2;
                    }
                }
            }
            return checks;
        }

        private static void CheckProduct(uint[] left, uint[] right, int width, BigInteger expected) {
            uint[] a = (uint[])left.Clone(), b = (uint[])right.Clone();
            uint[] output = new uint[width];
            bool overflow = expected.GetBitLength() > 32L * width;
            try {
                Radix2.Radix2Multiplier.Multiply(output, a, b);
                if (overflow || ToBigInteger(output) != expected) {
                    throw new InvalidOperationException($"R2 product differs for {left.Length}x{right.Length} into {width}.");
                }
            }
            catch (OverflowException) when (overflow) {
            }
            if (!a.AsSpan().SequenceEqual(left) || !b.AsSpan().SequenceEqual(right)) {
                throw new InvalidOperationException("R2 multiplication changed its inputs.");
            }
        }

        private static void CheckApi() {
            uint[] halfMax = new uint[256], power = new uint[257];
            Array.Fill(halfMax, uint.MaxValue);
            power[^1] = power[0] = 1;
            CheckWidth(halfMax, power);
            power[0] = 2;
            CheckWidth(halfMax, power);
            power[0] = 0;
            CheckWidth(power, power);

            Parallel.For(0, 24, i => {
                Random random = new(Seed + i);
                uint[] a = RandomLimbs(random, 257 + i), b = RandomLimbs(random, i % 2 == 0 ? 256 : 129);
                Radix2.BigUInt<Radix2.Double<ApiN256>> left = new(a, offset: 0), right = new(b, offset: 0);
                BigInteger expanded = Radix2.BigUInt<Radix2.Double<ApiN256>>.Mul<Radix2.Double<Radix2.Double<ApiN256>>>(left, right);
                if (expanded != ToBigInteger(a) * ToBigInteger(b)) {
                    throw new InvalidOperationException($"R2 parallel product {i} differs from BigInteger.");
                }
            });

            Radix2.BigUInt<ApiN256> scalar = new(123456789u);
            if ((BigInteger)(scalar * 0u) != 0 || (BigInteger)(scalar * (1ul << 42)) != ((BigInteger)123456789 << 42) ||
                (BigInteger)Radix2.BigUInt<ApiN256>.Mul<Radix2.Double<ApiN256>>(scalar, ulong.MaxValue) != (BigInteger)123456789 * ulong.MaxValue) {
                throw new InvalidOperationException("R2 scalar multiplication differs from BigInteger.");
            }
        }

        private static void CheckWidth(uint[] a, uint[] b) {
            Radix2.BigUInt<Radix2.Double<ApiN256>> left = new(a, offset: 0), right = new(b, offset: 0);
            BigInteger expected = ToBigInteger(a) * ToBigInteger(b);
            bool overflow = expected.GetBitLength() > Radix2.BigUInt<Radix2.Double<ApiN256>>.Bits;
            Verify(() => left * right);
            Verify(() => Radix2.BigUInt<Radix2.Double<ApiN256>>.Mul(left, right));
            Verify(() => Radix2.BigUInt<Radix2.Double<ApiN256>>.Mul<Radix2.Double<ApiN256>>(left, right));

            void Verify(Func<BigInteger> multiply) {
                try {
                    if (multiply() != expected || overflow) {
                        throw new InvalidOperationException("R2 public API width boundary differs from BigInteger.");
                    }
                }
                catch (OverflowException) when (overflow) {
                }
            }
        }
    }
}
