using AvxUInt;
using System.Numerics;

namespace AvxUIntTest {
    public static class ToStringTests<N> where N : struct, IConstant {
        public static void ToStringTest() {
            Random random = new(1234);

            for (int i = 0; i <= 2500; i++) {
                UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, random.Next(BigUInt<N>.Bits + 1));

                BigUInt<N> v = new(bits, enable_clone: false);
                BigInteger bi = v;

                Assert.AreEqual(bi.ToString(), v.ToString());

                Console.WriteLine(v);
            }

            Assert.AreEqual("0", BigUInt<N>.Zero.ToString());
        }

        public static void ToStringFullTest() {
            BigUInt<N> v = BigUInt<N>.Full;
            BigInteger bi = v;

            Assert.AreEqual(bi.ToString(), v.ToString());

            Console.WriteLine(v);
        }
    }

    [TestClass]
    public class ToStringTests {
        [TestMethod]
        public void ToHexcodeKeepsAllLimbsTest() {
            BigUInt<Pow2.N4> value = new(new uint[] { 0x01234567u, 0u, 0x80000000u, uint.MaxValue }, enable_clone: false);

            Assert.AreEqual("FFFFFFFF 80000000 00000000 01234567", value.ToHexcode());
            Assert.AreEqual("00000000 00000000 00000000 00000000", BigUInt<Pow2.N4>.Zero.ToHexcode());
        }

        [TestMethod]
        public void ToStringMatchesBigIntegerAcrossDecimalChunkBoundariesTest() {
            BigInteger radix = BigInteger.Pow(10, 18);
            BigInteger limbPairLimit = BigInteger.One << 64;
            foreach (BigInteger boundary in new[] { radix, limbPairLimit, radix * radix, BigInteger.Pow(radix, 4) }) {
                for (int offset = -1; offset <= 1; offset++) {
                    AssertDecimalFormatting(boundary + offset);
                }
            }

            Random random = new(1234);
            int bits = BigUInt<Pow2.N1024>.Bits;
            for (int i = 0; i < 8; i++) {
                uint[] limbs = UIntUtil.Random(random, BigUInt<Pow2.N1024>.Length, bits - i * 32);
                BigUInt<Pow2.N1024> value = new(limbs, enable_clone: false);
                BigInteger expected = value;
                Assert.AreEqual(expected.ToString(), value.ToString());
            }
        }

        [TestMethod]
        public void ToStringMatchesBigIntegerAcrossBinaryBlocksAndBufferSizesTest() {
            int[] boundaries = [.. Enumerable.Range(3, 15).Select(limbs => limbs * 32), 112, 168, 280, 392, 504, 560];
            foreach (int bit in boundaries.Distinct()) {
                BigInteger power = BigInteger.One << bit;
                AssertDecimalFormatting(power - 1);
                AssertDecimalFormatting(power);
                AssertDecimalFormatting(power + 1);
            }

            // The last binary block scales the low chunk into an exact multiple of 10^18.
            BigInteger factor = BigInteger.Pow(5, 18);
            foreach (BigInteger high in new[] { BigInteger.Zero, BigInteger.Pow(10, 54) }) {
                BigInteger multiple = (high + factor) << 56;
                AssertDecimalFormatting(multiple - 1);
                AssertDecimalFormatting(multiple);
                AssertDecimalFormatting(multiple + 1);
            }
        }

        private static void AssertDecimalFormatting(BigInteger expected) {
            uint[] limbs = new uint[BigUInt<Pow2.N256>.Length];
            BigInteger remaining = expected;
            for (int i = 0; remaining > 0; i++, remaining >>= 32) {
                limbs[i] = (uint)(remaining & uint.MaxValue);
            }

            BigUInt<Pow2.N256> value = new(limbs, enable_clone: false);
            Assert.AreEqual(expected.ToString(), value.ToString());
        }

        [TestMethod]
        public void ToStringTest() {
            ToStringTests<N4>.ToStringTest();
            ToStringTests<N5>.ToStringTest();
            ToStringTests<N6>.ToStringTest();
            ToStringTests<N7>.ToStringTest();
            ToStringTests<N8>.ToStringTest();
            ToStringTests<N9>.ToStringTest();
            ToStringTests<N10>.ToStringTest();
            ToStringTests<N11>.ToStringTest();
            ToStringTests<N12>.ToStringTest();
            ToStringTests<N13>.ToStringTest();
            ToStringTests<N14>.ToStringTest();
            ToStringTests<N15>.ToStringTest();
            ToStringTests<N16>.ToStringTest();
            ToStringTests<N17>.ToStringTest();
            ToStringTests<N18>.ToStringTest();
            ToStringTests<N19>.ToStringTest();
            ToStringTests<N20>.ToStringTest();
            ToStringTests<N21>.ToStringTest();
            ToStringTests<N22>.ToStringTest();
            ToStringTests<N23>.ToStringTest();
            ToStringTests<N24>.ToStringTest();
            ToStringTests<N25>.ToStringTest();
            ToStringTests<N31>.ToStringTest();
            ToStringTests<N32>.ToStringTest();
            ToStringTests<N33>.ToStringTest();
            ToStringTests<N47>.ToStringTest();
            ToStringTests<N48>.ToStringTest();
            ToStringTests<N50>.ToStringTest();
            ToStringTests<N53>.ToStringTest();
            ToStringTests<N56>.ToStringTest();
            ToStringTests<N59>.ToStringTest();
            ToStringTests<N63>.ToStringTest();
            ToStringTests<N64>.ToStringTest();
            ToStringTests<N65>.ToStringTest();
        }

        [TestMethod]
        public void ToStringFullTest() {
            ToStringTests<N4>.ToStringFullTest();
            ToStringTests<N5>.ToStringFullTest();
            ToStringTests<N6>.ToStringFullTest();
            ToStringTests<N7>.ToStringFullTest();
            ToStringTests<N8>.ToStringFullTest();
            ToStringTests<N9>.ToStringFullTest();
            ToStringTests<N10>.ToStringFullTest();
            ToStringTests<N11>.ToStringFullTest();
            ToStringTests<N12>.ToStringFullTest();
            ToStringTests<N13>.ToStringFullTest();
            ToStringTests<N14>.ToStringFullTest();
            ToStringTests<N15>.ToStringFullTest();
            ToStringTests<N16>.ToStringFullTest();
            ToStringTests<N17>.ToStringFullTest();
            ToStringTests<N18>.ToStringFullTest();
            ToStringTests<N19>.ToStringFullTest();
            ToStringTests<N20>.ToStringFullTest();
            ToStringTests<N21>.ToStringFullTest();
            ToStringTests<N22>.ToStringFullTest();
            ToStringTests<N23>.ToStringFullTest();
            ToStringTests<N24>.ToStringFullTest();
            ToStringTests<N25>.ToStringFullTest();
            ToStringTests<N31>.ToStringFullTest();
            ToStringTests<N32>.ToStringFullTest();
            ToStringTests<N33>.ToStringFullTest();
            ToStringTests<N47>.ToStringFullTest();
            ToStringTests<N48>.ToStringFullTest();
            ToStringTests<N50>.ToStringFullTest();
            ToStringTests<N53>.ToStringFullTest();
            ToStringTests<N56>.ToStringFullTest();
            ToStringTests<N59>.ToStringFullTest();
            ToStringTests<N63>.ToStringFullTest();
            ToStringTests<N64>.ToStringFullTest();
            ToStringTests<N65>.ToStringFullTest();
        }
    }
}
