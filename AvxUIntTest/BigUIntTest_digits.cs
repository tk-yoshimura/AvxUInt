using AvxUInt;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Numerics;

namespace AvxUIntTest {
    [TestClass]
    public class DigitsTests {
        [TestMethod]
        public void SignificantLimbScanAgreesWithBigIntegerAtEveryPositionTest() {
            foreach (int length in new[] { 0, 1, 7, 8, 9, 31, 32, 33, 65, 257 }) {
                uint[] limbs = new uint[length];
                Assert.AreEqual(0u, UIntUtil.Digits(limbs));
                Assert.AreEqual((uint)(length * 32), UIntUtil.LeadingZeroCount(limbs));
                Assert.AreEqual((0ul, (uint)(length * 32)), UIntUtil.TopUInt64(limbs));

                for (int i = 0; i < length; i++) {
                    int bit = (i * 13) & 31;
                    limbs[i] = 1u << bit;
                    BigInteger expected = BigInteger.One << (i * 32 + bit);
                    int bitLength = (int)expected.GetBitLength();
                    uint leadingZeros = (uint)(length * 32 - bitLength);

                    Assert.AreEqual((uint)((bitLength + 31) / 32), UIntUtil.Digits(limbs));
                    Assert.AreEqual(leadingZeros, UIntUtil.LeadingZeroCount(limbs));
                    Assert.AreEqual((1ul << 63, leadingZeros), UIntUtil.TopUInt64(limbs));
                    limbs[i] = 0;
                }
            }
        }

        [TestMethod]
        public void DigitsTest() {
            BigUInt<Pow2.N4> n1 = new(new UInt32[] { 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu }, enable_clone: false);
            BigUInt<Pow2.N4> n2 = new(new UInt32[] { 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0x7FFFFFFFu }, enable_clone: false);
            BigUInt<Pow2.N4> n3 = new(new UInt32[] { 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0x3FFFFFFFu }, enable_clone: false);
            BigUInt<Pow2.N4> n4 = new(new UInt32[] { 0xFFFFFFFFu, 0u, 0xFFFFFFFFu, 0x3FFFFFFFu }, enable_clone: false);
            BigUInt<Pow2.N4> n5 = new(new UInt32[] { 0x7FFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu }, enable_clone: false);
            BigUInt<Pow2.N4> n6 = new();
            BigUInt<Pow2.N4> n7 = new(1u);
            BigUInt<Pow2.N4> n8 = new(new UInt32[] { 0xFFFFFFFFu, 0xFFFFFFFFu, 0x7FFFFFFFu, 0u }, enable_clone: false);
            BigUInt<Pow2.N4> n9 = new(new UInt32[] { 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0u }, enable_clone: false);

            BigUInt<N13> n10 = new(new UInt32[] {
                0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu,
                0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu,
                0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu,
                0xFFFFFFFFu
            }, enable_clone: false);

            BigUInt<N13> n11 = new(new UInt32[] {
                0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu, 0xFFFFFFFFu,
                0xFFFFFFFFu, 0xFFFFFFFFu, 0, 0,
                0, 0, 0, 0,
                0
            }, enable_clone: false);

            BigUInt<N13> n12 = new(new UInt32[] {
                0xFFFFFFFFu, 0xFFFFFFFFu, 0, 0,
                0, 0, 0, 0,
                0, 0, 0, 0,
                0
            }, enable_clone: false);

            Assert.AreEqual(4u, n1.Digits);
            Assert.AreEqual(4u, n2.Digits);
            Assert.AreEqual(4u, n3.Digits);
            Assert.AreEqual(4u, n4.Digits);
            Assert.AreEqual(4u, n5.Digits);
            Assert.AreEqual(0u, n6.Digits);
            Assert.AreEqual(1u, n7.Digits);
            Assert.AreEqual(3u, n8.Digits);
            Assert.AreEqual(3u, n9.Digits);
            Assert.AreEqual(13u, n10.Digits);
            Assert.AreEqual(6u, n11.Digits);
            Assert.AreEqual(2u, n12.Digits);
        }
    }
}
