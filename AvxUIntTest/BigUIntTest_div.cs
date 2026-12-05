using AvxUInt;
using System.Numerics;

namespace AvxUIntTest {
    public static class DivTests<N> where N : struct, IConstant {
        public static void DivTest() {
            Random random = new(1234);

            List<(BigUInt<N> b, BigInteger n)> vs = new();

            int length = default(N).Value;
            for (int i = 1; i <= BigUInt<N>.Bits; i += 15) {
                UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, i);
                UInt32[] bits_swapbit = (UInt32[])bits.Clone();
                bits_swapbit[random.Next(length)] ^= 1u << random.Next(UIntUtil.UInt32Bits);
                UInt32[] bits_reverse = [.. bits_swapbit.Reverse()];

                BigUInt<N> b = new(bits, enable_clone: false);
                BigUInt<N> b_swapbit = new(bits_swapbit, enable_clone: false);
                BigUInt<N> b_reverse = new(bits_reverse, enable_clone: false);

                vs.Add((b, (BigInteger)b));
                vs.Add((b_swapbit, (BigInteger)b_swapbit));
                vs.Add((b_swapbit, (BigInteger)b_swapbit));
                vs.Add((b_reverse, (BigInteger)b_reverse));
            }
            {
                BigUInt<N> v = BigUInt<N>.Full;
                while (v > 0) {
                    vs.Add((v, v));
                    v >>= 15;
                }
            }

            vs.Add((1, 1));

            BigInteger maxn = BigUInt<N>.Full;

            Console.WriteLine($"length={BigUInt<N>.Length}");

            int normal_passes = 0, divzero_passes = 0;

            foreach ((BigUInt<N> v1, BigInteger n1) in vs) {
                foreach ((BigUInt<N> v2, BigInteger n2) in vs) {
                    if (n2 > 0) {
                        NormalTest(v1, n1, v2, n2);

                        normal_passes++;
                    }
                    else {
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            _ = v1 / v2;
                        });
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            _ = v1 % v2;
                        });

                        divzero_passes++;
                    }
                }
            }

            Console.WriteLine($"{nameof(normal_passes)}: {normal_passes}");
            Console.WriteLine($"{nameof(divzero_passes)}: {divzero_passes}");
        }

        public static void DivFullTest() {
            List<(BigUInt<N> v1, BigUInt<N> v2, BigInteger n1, BigInteger n2)> vs = new();
            BigInteger maxn = BigUInt<N>.Full, v = maxn / 2;

            while (v > 1) {
                BigInteger u = maxn / v;

                BigInteger v0 = v - 1, v1 = v, v2 = v + 1;
                BigInteger u0 = u - 1, u1 = u, u2 = u + 1;

                vs.Add((BigUInt<N>.Parse(v0.ToString()), BigUInt<N>.Parse(u0.ToString()), v0, u0));
                vs.Add((BigUInt<N>.Parse(v0.ToString()), BigUInt<N>.Parse(u1.ToString()), v0, u1));
                vs.Add((BigUInt<N>.Parse(v0.ToString()), BigUInt<N>.Parse(u2.ToString()), v0, u2));

                vs.Add((BigUInt<N>.Parse(v1.ToString()), BigUInt<N>.Parse(u0.ToString()), v1, u0));
                vs.Add((BigUInt<N>.Parse(v1.ToString()), BigUInt<N>.Parse(u1.ToString()), v1, u1));
                vs.Add((BigUInt<N>.Parse(v1.ToString()), BigUInt<N>.Parse(u2.ToString()), v1, u2));

                vs.Add((BigUInt<N>.Parse(v2.ToString()), BigUInt<N>.Parse(u0.ToString()), v2, u0));
                vs.Add((BigUInt<N>.Parse(v2.ToString()), BigUInt<N>.Parse(u1.ToString()), v2, u1));
                vs.Add((BigUInt<N>.Parse(v2.ToString()), BigUInt<N>.Parse(u2.ToString()), v2, u2));

                v >>= 1;
            }

            Console.WriteLine($"length={BigUInt<N>.Length}");

            int normal_passes = 0, divzero_passes = 0;

            foreach ((BigUInt<N> v1, BigUInt<N> v2, BigInteger n1, BigInteger n2) in vs) {
                if (n2 > 0) {
                    NormalTest(v1, n1, v2, n2);

                    normal_passes++;
                }
                else {
                    Assert.ThrowsExactly<DivideByZeroException>(() => {
                        _ = v1 / v2;
                    });
                    Assert.ThrowsExactly<DivideByZeroException>(() => {
                        _ = v1 % v2;
                    });

                    divzero_passes++;
                }
            }

            Console.WriteLine($"{nameof(normal_passes)}: {normal_passes}");
            Console.WriteLine($"{nameof(divzero_passes)}: {divzero_passes}");
        }

        public static void DivSparseTest() {
            Random random = new(1234);

            List<(BigUInt<N> b, BigInteger n)> vs = new();

            int length = default(N).Value;
            for (int i = 0; i < 100; i++) {
                UInt32[] bits = [.. (new UInt32[length]).Select(_ => random.Next(4) > 1 ? 0u : 1u << random.Next(32))];

                BigUInt<N> b = new(bits, enable_clone: false);

                vs.Add((b, (BigInteger)b));
            }
            for (int i = 0; i < 100; i++) {
                UInt32[] bits = [.. (new UInt32[length]).Select(_ => random.Next(8) > 1 ? 0u : 1u << random.Next(32))];

                BigUInt<N> b = new(bits, enable_clone: false);

                vs.Add((b, (BigInteger)b));
            }
            {
                BigUInt<N> v = BigUInt<N>.Full;
                while (v > 0) {
                    vs.Add((v, v));
                    v >>= 15;
                }
            }

            vs.Add((1, 1));

            BigInteger maxn = BigUInt<N>.Full;

            Console.WriteLine($"length={BigUInt<N>.Length}");

            int normal_passes = 0, divzero_passes = 0;

            foreach ((BigUInt<N> v1, BigInteger n1) in vs) {
                foreach ((BigUInt<N> v2, BigInteger n2) in vs) {
                    if (n2 > 0) {
                        NormalTest(v1, n1, v2, n2);

                        normal_passes++;
                    }
                    else {
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            _ = v1 / v2;
                        });
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            _ = v1 % v2;
                        });

                        divzero_passes++;
                    }
                }
            }

            Console.WriteLine($"{nameof(normal_passes)}: {normal_passes}");
            Console.WriteLine($"{nameof(divzero_passes)}: {divzero_passes}");
        }

        public static void DivBlockTest() {
            Random random = new(1234);

            List<(BigUInt<N> b, BigInteger n)> vs = new();

            int length = default(N).Value;
            for (int i = 0; i < 100; i++) {
                UInt32[] bits = [.. (new UInt32[length]).Select(_ => random.Next(4) > 1 ? 0u : ~0u)];

                BigUInt<N> b = new(bits, enable_clone: false);

                vs.Add((b, (BigInteger)b));
            }
            for (int i = 0; i < 100; i++) {
                UInt32[] bits = [.. (new UInt32[length]).Select(_ => random.Next(8) > 1 ? 0u : ~0u)];

                BigUInt<N> b = new(bits, enable_clone: false);

                vs.Add((b, (BigInteger)b));
            }
            {
                BigUInt<N> v = BigUInt<N>.Full;
                while (v > 0) {
                    vs.Add((v, v));
                    v >>= 15;
                }
            }

            vs.Add((1, 1));

            BigInteger maxn = BigUInt<N>.Full;

            Console.WriteLine($"length={BigUInt<N>.Length}");

            int normal_passes = 0, divzero_passes = 0;

            foreach ((BigUInt<N> v1, BigInteger n1) in vs) {
                foreach ((BigUInt<N> v2, BigInteger n2) in vs) {
                    if (n2 > 0) {
                        NormalTest(v1, n1, v2, n2);

                        normal_passes++;
                    }
                    else {
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            _ = v1 / v2;
                        });
                        Assert.ThrowsExactly<DivideByZeroException>(() => {
                            _ = v1 % v2;
                        });

                        divzero_passes++;
                    }
                }
            }

            Console.WriteLine($"{nameof(normal_passes)}: {normal_passes}");
            Console.WriteLine($"{nameof(divzero_passes)}: {divzero_passes}");
        }

        private static void NormalTest(BigUInt<N> v1, BigInteger n1, BigUInt<N> v2, BigInteger n2) {
            BigInteger q = n1 / n2, r = n1 % n2;

            Assert.AreEqual(q, (BigInteger)(v1 / v2), $"{n1}/{n2}");
            Assert.AreEqual(r, (BigInteger)(v1 % v2), $"{n1}%{n2}");

            if (v1.Digits <= 2) {
                Assert.AreEqual(q, (BigInteger)(UIntUtil.Pack(v1.Value[1], v1.Value[0]) / v2), $"{n1}/{n2}");
                Assert.AreEqual(r, (BigInteger)(UIntUtil.Pack(v1.Value[1], v1.Value[0]) % v2), $"{n1}%{n2}");
            }

            if (v1.Digits <= 1) {
                Assert.AreEqual(q, (BigInteger)(v1.Value[0] / v2), $"{n1}/{n2}");
                Assert.AreEqual(r, (BigInteger)(v1.Value[0] % v2), $"{n1}%{n2}");
            }

            if (v2.Digits <= 2) {
                Assert.AreEqual(q, (BigInteger)(v1 / UIntUtil.Pack(v2.Value[1], v2.Value[0])), $"{n1}/{n2}");
                Assert.AreEqual(r, (BigInteger)(v1 % UIntUtil.Pack(v2.Value[1], v2.Value[0])), $"{n1}%{n2}");
            }

            if (v2.Digits <= 1) {
                Assert.AreEqual(q, (BigInteger)(v1 / v2.Value[0]), $"{n1}/{n2}");
                Assert.AreEqual(r, (BigInteger)(v1 % v2.Value[0]), $"{n1}%{n2}");
            }
        }
    }

    [TestClass]
    public class DivTests {
        [TestMethod]
        public void BuiltInDividendDivRemHandlesBothSmallerAndLargerDivisorsTest() {
            BigUInt<N4> three = new(3u), twoLimbs = new(1ul << 32), threeLimbs = new(new uint[] { 0, 0, 1 }, offset: 0);
            Assert.AreEqual((3u, 1u), BigUInt<N4>.DivRem(10u, three));
            Assert.AreEqual((0u, uint.MaxValue), BigUInt<N4>.DivRem(uint.MaxValue, twoLimbs));
            Assert.AreEqual((1ul, (ulong)uint.MaxValue), BigUInt<N4>.DivRem((1ul << 33) - 1, twoLimbs));
            Assert.AreEqual((0ul, ulong.MaxValue), BigUInt<N4>.DivRem(ulong.MaxValue, threeLimbs));
            Assert.ThrowsExactly<DivideByZeroException>(() => BigUInt<N4>.DivRem(10u, BigUInt<N4>.Zero));
            Assert.ThrowsExactly<DivideByZeroException>(() => BigUInt<N4>.DivRem(10ul, BigUInt<N4>.Zero));
        }

        [TestMethod]
        public void ArrayDivRemAccumulatesTheQuotientAndReplacesTheDividendWithTheRemainderTest() {
            foreach (ulong divisor in new[] { 3ul, uint.MaxValue, 3ul << 32, (1ul << 32) + 13, 0x80000001ul << 32, (1ul << 63) + 1 }) {
                BigInteger d = divisor;
                uint[] denominator = [.. new BigUInt<N8>(divisor).Value];
                foreach (BigInteger dividend in new[] { BigInteger.Zero, d - 1, d, 2 * d + 1, (d << 95) + 123 }) {
                    BigInteger expectedQuotient = BigInteger.DivRem(dividend, d, out BigInteger expectedRemainder);
                    uint[] remainder = [.. BigUInt<N8>.Parse(dividend.ToString()).Value];
                    uint[] quotient = [.. new BigUInt<N8>(uint.MaxValue).Value];
                    Verify(quotient, remainder, (q, r) => UIntUtil.DivRem(q, r, denominator), expectedQuotient, expectedRemainder);
                    Verify(quotient, remainder, (q, r) => UIntUtil.DivRem(q, r, divisor), expectedQuotient, expectedRemainder);
                    Assert.AreEqual(d, (BigInteger)new BigUInt<N8>(denominator, enable_clone: false));
                }
            }

            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.DivRem(new uint[8], [], 3u));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.DivRem(new uint[8], [1u], (1ul << 32) + 13));
            Assert.ThrowsExactly<DivideByZeroException>(() => UIntUtil.DivRem(new uint[8], [3u], new uint[8]));

            static void Verify(uint[] initialQuotient, uint[] dividend, Action<uint[], uint[]> divide,
                BigInteger expectedQuotient, BigInteger expectedRemainder) {
                uint[] quotient = (uint[])initialQuotient.Clone(), remainder = (uint[])dividend.Clone();
                divide(quotient, remainder);
                Assert.AreEqual(expectedQuotient + uint.MaxValue, (BigInteger)new BigUInt<N8>(quotient, enable_clone: false));
                Assert.AreEqual(expectedRemainder, (BigInteger)new BigUInt<N8>(remainder, enable_clone: false));
            }
        }

        [TestMethod]
        public void ScalarDivisionMatchesBigIntegerAcrossOddWidthsAndNormalizedDivisorsTest() {
            Random random = new(1709);
            ulong[] divisors = [3u, 1000000007u, uint.MaxValue, 1ul << 32, (1ul << 32) + 1, ulong.MaxValue];
            divisors = [.. divisors, .. Enumerable.Range(33, 31).Select(bit => (1ul << bit) | (uint)random.Next(1, int.MaxValue))];

            foreach (int digits in new[] { 3, 4, 7, 8, 31, 32, 33, 64, 65 }) {
                uint[] limbs = UIntUtil.Random(random, BigUInt<N65>.Length, digits * 32);
                limbs[digits - 1] |= 0x80000000u;
                BigUInt<N65> input = new(limbs, enable_clone: false);
                BigInteger dividend = input;
                foreach (ulong divisor in divisors) {
                    Verify(input, dividend, divisor);
                }
                Assert.AreEqual(dividend, (BigInteger)input);
            }

            foreach (ulong divisor in divisors) {
                BigInteger exact = ((BigInteger.One << 64) + uint.MaxValue) * divisor;
                for (int offset = -1; offset <= 1; offset++) {
                    BigInteger dividend = exact + offset;
                    Verify(BigUInt<N65>.Parse(dividend.ToString()), dividend, divisor);
                }
            }

            static void Verify(BigUInt<N65> input, BigInteger dividend, ulong divisor) {
                BigInteger expectedQuotient = BigInteger.DivRem(dividend, divisor, out BigInteger expectedRemainder);
                (BigUInt<N65> quotient, ulong remainder) = BigUInt<N65>.DivRem(input, divisor);
                Assert.AreEqual(expectedQuotient, (BigInteger)quotient);
                Assert.AreEqual((ulong)expectedRemainder, remainder);
                Assert.AreEqual(quotient, input / divisor);
                Assert.AreEqual(remainder, input % divisor);
            }
        }

        [TestMethod]
        public void ScalarSizedBigUIntDivisorsWorkWithSameAndMixedWidthsTest() {
            BigUInt<N65> dividend = BigUInt<N65>.Full;
            BigInteger expectedDividend = dividend;

            foreach (ulong divisor in new[] { 1u, 3u, uint.MaxValue, 1ul << 32, (1ul << 32) + 1, 1ul << 63, ulong.MaxValue }) {
                BigInteger expectedQuotient = BigInteger.DivRem(expectedDividend, divisor, out BigInteger expectedRemainder);
                BigUInt<N65> sameWidth = new(divisor);
                BigUInt<N8> mixedWidth = new(divisor);

                var result = BigUInt<N65>.DivRem(dividend, sameWidth);
                var mixed = BigUInt<N8>.DivRem(dividend, mixedWidth);
                Assert.AreEqual(expectedQuotient, (BigInteger)result.q);
                Assert.AreEqual(expectedRemainder, (BigInteger)result.r);
                Assert.AreEqual(result.q, dividend / sameWidth);
                Assert.AreEqual(result.r, dividend % sameWidth);
                Assert.AreEqual(result.q, mixed.q);
                Assert.AreEqual(expectedRemainder, (BigInteger)mixed.r);
            }

            Assert.ThrowsExactly<DivideByZeroException>(() => BigUInt<N65>.DivRem(dividend, BigUInt<N65>.Zero));
            Assert.ThrowsExactly<DivideByZeroException>(() => BigUInt<N65>.Div(dividend, BigUInt<N65>.Zero));
            Assert.ThrowsExactly<DivideByZeroException>(() => BigUInt<N65>.Rem(dividend, BigUInt<N65>.Zero));
            Assert.IsTrue(dividend.IsFull);
        }

        [TestMethod]
        public void ScalarQuotientAndRemainderUseTheEffectiveWidthTest() {
            uint[] oneLimbQuotient = new uint[1];
            Assert.AreEqual(17ul, UIntUtil.DivideByUInt64([17u], (1ul << 32) + 1, oneLimbQuotient));
            Assert.AreEqual(0u, oneLimbQuotient[0]);

            BigUInt<Pow2.N256>[] inputs = [
                BigUInt<Pow2.N256>.Zero,
                new(7u),
                new(0x1122334455667788ul),
                new(new uint[] { uint.MaxValue, 0u, 0x80000000u }, offset: 0),
                BigUInt<Pow2.N256>.Full,
            ];
            uint[] divisors32 = [1u, 3u, 1000000007u, 0x80000000u, uint.MaxValue];
            ulong[] divisors64 = [1ul << 32, (1ul << 32) + 1ul, 0x8000000100000001ul, ulong.MaxValue];

            foreach (BigUInt<Pow2.N256> input in inputs) {
                BigInteger dividend = input;
                foreach (uint divisor in divisors32) {
                    BigInteger quotient = BigInteger.DivRem(dividend, divisor, out BigInteger remainder);
                    var actual32 = BigUInt<Pow2.N256>.DivRem(input, divisor);
                    var actual64 = BigUInt<Pow2.N256>.DivRem(input, (ulong)divisor);

                    Assert.AreEqual(quotient, (BigInteger)actual32.q);
                    Assert.AreEqual((uint)remainder, actual32.r);
                    Assert.AreEqual(actual32.q, actual64.q);
                    Assert.AreEqual((ulong)remainder, actual64.r);
                    Assert.AreEqual(actual32.q, input / divisor);
                    Assert.AreEqual((ulong)remainder, input % (ulong)divisor);
                }
                foreach (ulong divisor in divisors64) {
                    BigInteger quotient = BigInteger.DivRem(dividend, divisor, out BigInteger remainder);
                    var actual = BigUInt<Pow2.N256>.DivRem(input, divisor);

                    Assert.AreEqual(quotient, (BigInteger)actual.q);
                    Assert.AreEqual((ulong)remainder, actual.r);
                    Assert.AreEqual(actual.q, input / divisor);
                    Assert.AreEqual(actual.r, input % divisor);
                }
                Assert.AreEqual(dividend, (BigInteger)input);
            }

            BigUInt<Pow2.N256> nonzero = new(1u);
            Assert.ThrowsExactly<DivideByZeroException>(() => BigUInt<Pow2.N256>.DivRem(nonzero, 0u));
            Assert.ThrowsExactly<DivideByZeroException>(() => BigUInt<Pow2.N256>.DivRem(nonzero, 0ul));
        }

        [TestMethod]
        public void WideDivRemHandlesPaddedDivisorsAndShrinkingRemaindersTest() {
            BigUInt<Pow2.N256> paddedDivisor = new(new uint[] { 0x12345678u, 0u, 0xF0000001u }, offset: 0);
            BigUInt<Pow2.N256> longDivisor = new(new uint[] { uint.MaxValue, 0x80000000u, 1u }, offset: 125);
            BigUInt<Pow2.N256> dense = BigUInt<Pow2.N256>.Full;
            (BigUInt<Pow2.N256> Dividend, BigUInt<Pow2.N256> Divisor)[] cases = [
                (dense, paddedDivisor), (dense, longDivisor), (dense, dense >> 1),
                (paddedDivisor, paddedDivisor), (new(13u), longDivisor),
            ];

            foreach (var test in cases) {
                BigInteger dividend = test.Dividend, divisor = test.Divisor;
                BigInteger quotient = BigInteger.DivRem(dividend, divisor, out BigInteger remainder);
                var actual = BigUInt<Pow2.N256>.DivRem(test.Dividend, test.Divisor);

                Assert.AreEqual(quotient, (BigInteger)actual.q);
                Assert.AreEqual(remainder, (BigInteger)actual.r);
                Assert.AreEqual(remainder, (BigInteger)(test.Dividend % test.Divisor));
                Assert.AreEqual(dividend, (BigInteger)test.Dividend);
                Assert.AreEqual(divisor, (BigInteger)test.Divisor);
            }
        }

        [TestMethod]
        public void WidePowerOfTwoDivisorsMatchBigIntegerForSameAndMixedWidthsTest() {
            BigUInt<Pow2.N128> full = BigUInt<Pow2.N128>.Full;
            foreach (int shift in new[] { 63, 64, 65, 95, 96, 127, 128, 255, 256, 1023 }) {
                BigUInt<Pow2.N32> narrow = new BigUInt<Pow2.N32>(1u) << shift;
                BigUInt<Pow2.N128> wide = narrow.Convert<Pow2.N128>();
                BigInteger divisor = BigInteger.One << shift;
                BigUInt<Pow2.N128>[] dividends = [BigUInt<Pow2.N128>.Zero, wide - 1u, wide, wide + 1u, full];

                foreach (BigUInt<Pow2.N128> a in dividends) {
                    BigInteger dividend = a;
                    BigInteger quotient = BigInteger.DivRem(dividend, divisor, out BigInteger remainder);
                    var same = BigUInt<Pow2.N128>.DivRem(a, wide);
                    var mixed = BigUInt<Pow2.N32>.DivRem(a, narrow);
                    string context = $"divisor 2^{shift}, dividend has {a.Digits} limbs";

                    Assert.AreEqual(quotient, (BigInteger)same.q, context);
                    Assert.AreEqual(remainder, (BigInteger)same.r, context);
                    Assert.AreEqual(quotient, (BigInteger)mixed.q, context);
                    Assert.AreEqual(remainder, (BigInteger)mixed.r, context);
                    Assert.AreEqual(same.q, a / wide, context);
                    Assert.AreEqual(same.r, a % wide, context);
                    Assert.AreEqual(mixed.q, BigUInt<Pow2.N32>.Div(a, narrow), context);
                    Assert.AreEqual(mixed.r, BigUInt<Pow2.N32>.Rem(a, narrow), context);
                    Assert.AreEqual(dividend, (BigInteger)a, context);
                }

                Assert.AreEqual(divisor, (BigInteger)narrow);
                Assert.AreEqual(divisor, (BigInteger)wide);
            }
        }

        [TestMethod]
        public void MixedWidthRemainderOnlyHandlesNearPowerDivisorsAndIndependentResultsTest() {
            BigUInt<Pow2.N32> divisor = (new BigUInt<Pow2.N32>(1u) << 77) + 1u;
            BigUInt<Pow2.N128> small = new(7u), full = BigUInt<Pow2.N128>.Full;
            BigUInt<Pow2.N128>[] cases = [small, divisor.Convert<Pow2.N128>(), full];
            foreach (BigUInt<Pow2.N128> dividend in cases) {
                BigInteger reference = dividend;
                BigInteger expected = BigInteger.DivRem(reference, divisor, out BigInteger remainder);
                Assert.AreEqual(remainder, (BigInteger)BigUInt<Pow2.N32>.Rem(dividend, divisor));
                Assert.AreEqual(expected, (BigInteger)BigUInt<Pow2.N32>.Div(dividend, divisor));
                Assert.AreEqual(reference, (BigInteger)dividend);
            }

            BigUInt<Pow2.N128> sameWidth = BigUInt<Pow2.N128>.Rem(small, divisor.Convert<Pow2.N128>());
            Assert.AreEqual(7u, sameWidth[0]);
            BigUInt<Pow2.N128>.RightShift(sameWidth, 1, enable_clone: false);
            Assert.AreEqual(7u, small[0]);
        }

        [TestMethod]
        public void ScalarRemainderAtLimbBoundariesTest() {
            uint[] limbs = new uint[256];
            limbs[0] = uint.MaxValue;
            limbs[127] = 0x80000000u;
            limbs[^1] = uint.MaxValue;

            BigUInt<Pow2.N256> value = new(limbs, enable_clone: true);
            BigInteger expected = (BigInteger)limbs[0] + ((BigInteger)limbs[127] << (127 * 32)) +
                ((BigInteger)limbs[^1] << (255 * 32));

            foreach (uint divisor in new[] { 1u, 2u, 3u, 1000000007u, 0x80000000u, uint.MaxValue }) {
                Assert.AreEqual((uint)(expected % divisor), value % divisor, $"divisor={divisor}");
            }
            Assert.AreEqual(0u, BigUInt<Pow2.N256>.Zero % 3u);
            Assert.ThrowsExactly<DivideByZeroException>(() => { _ = value % 0u; });
            CollectionAssert.AreEqual(limbs, value.Value.ToArray());
        }

        [TestMethod]
        public void DivTest() {
            DivTests<N4>.DivTest();
            DivTests<N5>.DivTest();
            DivTests<N6>.DivTest();
            DivTests<N7>.DivTest();
            DivTests<N8>.DivTest();
            DivTests<N9>.DivTest();
            DivTests<N10>.DivTest();
            DivTests<N11>.DivTest();
            DivTests<N12>.DivTest();
            DivTests<N13>.DivTest();
            DivTests<N14>.DivTest();
            DivTests<N15>.DivTest();
            DivTests<N16>.DivTest();
            DivTests<N17>.DivTest();
            DivTests<N18>.DivTest();
            DivTests<N19>.DivTest();
            DivTests<N20>.DivTest();
            DivTests<N21>.DivTest();
            DivTests<N22>.DivTest();
            DivTests<N23>.DivTest();
            DivTests<N24>.DivTest();
            DivTests<N25>.DivTest();
            DivTests<N31>.DivTest();
            DivTests<N32>.DivTest();
            DivTests<N33>.DivTest();
            DivTests<N47>.DivTest();
            DivTests<N48>.DivTest();
            DivTests<N50>.DivTest();
            DivTests<N53>.DivTest();
            DivTests<N56>.DivTest();
            DivTests<N59>.DivTest();
            DivTests<N63>.DivTest();
            DivTests<N64>.DivTest();
            DivTests<N65>.DivTest();
        }

        [TestMethod]
        public void DivFullTest() {
            DivTests<N4>.DivFullTest();
            DivTests<N5>.DivFullTest();
            DivTests<N6>.DivFullTest();
            DivTests<N7>.DivFullTest();
            DivTests<N8>.DivFullTest();
            DivTests<N9>.DivFullTest();
            DivTests<N10>.DivFullTest();
            DivTests<N11>.DivFullTest();
            DivTests<N12>.DivFullTest();
            DivTests<N13>.DivFullTest();
            DivTests<N14>.DivFullTest();
            DivTests<N15>.DivFullTest();
            DivTests<N16>.DivFullTest();
            DivTests<N17>.DivFullTest();
            DivTests<N18>.DivFullTest();
            DivTests<N19>.DivFullTest();
            DivTests<N20>.DivFullTest();
            DivTests<N21>.DivFullTest();
            DivTests<N22>.DivFullTest();
            DivTests<N23>.DivFullTest();
            DivTests<N24>.DivFullTest();
            DivTests<N25>.DivFullTest();
            DivTests<N31>.DivFullTest();
            DivTests<N32>.DivFullTest();
            DivTests<N33>.DivFullTest();
            DivTests<N47>.DivFullTest();
            DivTests<N48>.DivFullTest();
            DivTests<N50>.DivFullTest();
            DivTests<N53>.DivFullTest();
            DivTests<N56>.DivFullTest();
            DivTests<N59>.DivFullTest();
            DivTests<N63>.DivFullTest();
            DivTests<N64>.DivFullTest();
            DivTests<N65>.DivFullTest();
        }

        [TestMethod]
        public void DivSparseTest() {
            DivTests<N4>.DivSparseTest();
            DivTests<N5>.DivSparseTest();
            DivTests<N6>.DivSparseTest();
            DivTests<N7>.DivSparseTest();
            DivTests<N8>.DivSparseTest();
            DivTests<N9>.DivSparseTest();
            DivTests<N10>.DivSparseTest();
            DivTests<N11>.DivSparseTest();
            DivTests<N12>.DivSparseTest();
            DivTests<N13>.DivSparseTest();
            DivTests<N14>.DivSparseTest();
            DivTests<N15>.DivSparseTest();
            DivTests<N16>.DivSparseTest();
            DivTests<N17>.DivSparseTest();
            DivTests<N18>.DivSparseTest();
            DivTests<N19>.DivSparseTest();
            DivTests<N20>.DivSparseTest();
            DivTests<N21>.DivSparseTest();
            DivTests<N22>.DivSparseTest();
            DivTests<N23>.DivSparseTest();
            DivTests<N24>.DivSparseTest();
            DivTests<N25>.DivSparseTest();
            DivTests<N31>.DivSparseTest();
            DivTests<N32>.DivSparseTest();
            DivTests<N33>.DivSparseTest();
            DivTests<N47>.DivSparseTest();
            DivTests<N48>.DivSparseTest();
            DivTests<N50>.DivSparseTest();
            DivTests<N53>.DivSparseTest();
            DivTests<N56>.DivSparseTest();
            DivTests<N59>.DivSparseTest();
            DivTests<N63>.DivSparseTest();
            DivTests<N64>.DivSparseTest();
            DivTests<N65>.DivSparseTest();
        }

        [TestMethod]
        public void DivBlockTest() {
            DivTests<N4>.DivBlockTest();
            DivTests<N5>.DivBlockTest();
            DivTests<N6>.DivBlockTest();
            DivTests<N7>.DivBlockTest();
            DivTests<N8>.DivBlockTest();
            DivTests<N9>.DivBlockTest();
            DivTests<N10>.DivBlockTest();
            DivTests<N11>.DivBlockTest();
            DivTests<N12>.DivBlockTest();
            DivTests<N13>.DivBlockTest();
            DivTests<N14>.DivBlockTest();
            DivTests<N15>.DivBlockTest();
            DivTests<N16>.DivBlockTest();
            DivTests<N17>.DivBlockTest();
            DivTests<N18>.DivBlockTest();
            DivTests<N19>.DivBlockTest();
            DivTests<N20>.DivBlockTest();
            DivTests<N21>.DivBlockTest();
            DivTests<N22>.DivBlockTest();
            DivTests<N23>.DivBlockTest();
            DivTests<N24>.DivBlockTest();
            DivTests<N25>.DivBlockTest();
            DivTests<N31>.DivBlockTest();
            DivTests<N32>.DivBlockTest();
            DivTests<N33>.DivBlockTest();
            DivTests<N47>.DivBlockTest();
            DivTests<N48>.DivBlockTest();
            DivTests<N50>.DivBlockTest();
            DivTests<N53>.DivBlockTest();
            DivTests<N56>.DivBlockTest();
            DivTests<N59>.DivBlockTest();
            DivTests<N63>.DivBlockTest();
            DivTests<N64>.DivBlockTest();
            DivTests<N65>.DivBlockTest();
        }
    }
}
