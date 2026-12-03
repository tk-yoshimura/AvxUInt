using AvxUInt;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Numerics;
using N256 = AvxUInt.Pow2.N256;
using N512 = AvxUInt.Pow2.N512;
using N1024 = AvxUInt.Pow2.N1024;

namespace AvxUIntTest {
    [TestClass]
    public class Radix2Tests {
        [TestMethod]
        public void MultiplyAcrossRecursionAndTileBoundariesTest() {
            (int Left, int Right)[] shapes = [
                (31, 8), (129, 16), (128, 127), (128, 128), (129, 129),
                (256, 128), (257, 128), (383, 191), (511, 255),
            ];

            foreach ((int left, int right) in shapes) {
                AssertExpandedProduct(CreateLimbs(left, uint.MaxValue), CreateLimbs(right, 0x80000001u));
            }
        }

        [TestMethod]
        public void MultiplyWithEachKaratsubaDifferenceSignTest() {
            uint[] positiveDifference = CreateHalves(3u, 5u);
            uint[] negativeDifference = CreateHalves(5u, 3u);
            uint[] zeroDifference = CreateHalves(7u, 7u);

            AssertExpandedProduct(positiveDifference, positiveDifference);
            AssertExpandedProduct(positiveDifference, negativeDifference);
            AssertExpandedProduct(positiveDifference, zeroDifference);
        }

        [TestMethod]
        public void MultiplyWithEmptyChildAndSparseTileRowTest() {
            uint[] left = CreateLimbs(512, uint.MaxValue), right = CreateLimbs(512, 0xF0000001u);
            Array.Clear(left, 0, 128);
            Array.Clear(right, 192, 16);

            AssertExpandedProduct(left, right);
        }

        [TestMethod]
        public void MultiplyFixedWidthChecksUpperLimbTest() {
            uint[] a = CreateLimbs(128, uint.MaxValue), b = CreateLimbs(129, uint.MaxValue);
            a[^1] = b[^1] = 1u;
            BigUInt<N256> left = new(a, offset: 0), fits = new(b, offset: 0);
            BigInteger expected = ReferenceValue(a) * ReferenceValue(b);

            Assert.AreEqual(expected, (BigInteger)(left * fits));
            Assert.AreEqual(expected, (BigInteger)BigUInt<N256>.Mul(fits, left));

            BigUInt<N256> fullLeft = new(CreateLimbs(128, uint.MaxValue), offset: 0);
            BigUInt<N256> fullRight = new(CreateLimbs(129, uint.MaxValue), offset: 0);
            BigUInt<N256> tooWide = new(CreateLimbs(130, uint.MaxValue), offset: 0);

            Assert.ThrowsExactly<OverflowException>(() => { _ = fullLeft * fullRight; });
            Assert.ThrowsExactly<OverflowException>(() => { _ = fullLeft * tooWide; });
        }

        private static void AssertExpandedProduct(uint[] left, uint[] right) {
            BigUInt<N512> a = new(left, offset: 0), b = new(right, offset: 0);
            BigInteger expected = ReferenceValue(left) * ReferenceValue(right);

            Assert.AreEqual(expected, (BigInteger)BigUInt<N512>.Mul<N1024>(a, b), $"{left.Length} × {right.Length} limbs");
            Assert.AreEqual(expected, (BigInteger)BigUInt<N512>.Mul<N1024>(b, a), $"{right.Length} × {left.Length} limbs");
            Assert.AreEqual(ReferenceValue(left), (BigInteger)a);
            Assert.AreEqual(ReferenceValue(right), (BigInteger)b);
        }

        private static uint[] CreateLimbs(int length, uint value) {
            uint[] limbs = new uint[length];
            Array.Fill(limbs, value);
            return limbs;
        }

        private static uint[] CreateHalves(uint low, uint high) {
            uint[] limbs = new uint[256];
            limbs.AsSpan(0, 128).Fill(low);
            limbs.AsSpan(128).Fill(high);
            return limbs;
        }

        private static BigInteger ReferenceValue(ReadOnlySpan<uint> limbs) {
            BigInteger value = BigInteger.Zero;
            for (int i = limbs.Length - 1; i >= 0; i--) {
                value = (value << 32) | limbs[i];
            }
            return value;
        }
    }
}
