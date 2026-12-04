using AvxUInt;

namespace AvxUIntTest {
    [TestClass]
    public class MatchBitsTests {
        [TestMethod]
        public void EmptyLogicalPrefixesAndIdenticalValuesHaveNoDifferencesTest() {
            uint[] a = [0x80000000u, uint.MaxValue], b = [3u, 9u, 17u];
            Assert.IsTrue(UIntUtil.Equal(0, a, b));
            Assert.IsTrue(UIntUtil.LessThanOrEqual(0, a, b));
            Assert.IsTrue(UIntUtil.GreaterThanOrEqual(0, a, b));
            Assert.IsTrue(UIntUtil.IsZero(0, a));
            Assert.IsFalse(UIntUtil.IsFull(0, b));
            Assert.AreEqual(0u, UIntUtil.MatchBits(0, a, b));

            BigUInt<N4> value = new(a, offset: 0);
            Assert.AreEqual((uint)BigUInt<N4>.Bits, BigUInt<N4>.MatchBits(value, value.Copy()));
        }

        [TestMethod]
        public void LeadingBitAndOrderingComparisonsRespectVectorAndPrefixBoundariesTest() {
            const uint HighBit = 0x80000000u;
            foreach (int length in new[] { 1, 2, 7, 8, 9, 31, 32, 33, 39, 40, 41, 63, 64, 65, 128, 129, 1024 }) {
                uint[] left = new uint[length + 1], right = new uint[length + 2];
                left.AsSpan(0, length).Fill(HighBit);
                right.AsSpan(0, length).Fill(HighBit);
                right[length] = uint.MaxValue;

                uint prefix = (uint)length;
                Assert.AreEqual(prefix * 32, UIntUtil.MatchBits(prefix, left, right));
                Assert.IsTrue(UIntUtil.LessThanOrEqual(prefix, left, right));
                Assert.IsTrue(UIntUtil.GreaterThanOrEqual(prefix, left, right));
                Assert.AreEqual(prefix * 32, UIntUtil.MatchBits(prefix, left, left));

                int[] indices = [0, length - 41, length - 40, length - 33, length - 32,
                    length - 9, length - 8, length - 2, length - 1];
                foreach (int index in indices.Where(i => i >= 0).Distinct()) {
                    if (index > 0) {
                        left[0] = 0u;
                        right[0] = uint.MaxValue;
                    }
                    right[index] = HighBit - 1u;
                    uint matching = (uint)(length - 1 - index) * 32u;
                    string context = $"prefix {length}, differing limb {index}";
                    Assert.AreEqual(matching, UIntUtil.MatchBits(prefix, left, right), context);
                    Assert.AreEqual(matching, UIntUtil.MatchBits(prefix, right, left), context);
                    Assert.IsTrue(UIntUtil.GreaterThanOrEqual(prefix, left, right), context);
                    Assert.IsFalse(UIntUtil.LessThanOrEqual(prefix, left, right), context);
                    Assert.IsFalse(UIntUtil.GreaterThanOrEqual(prefix, right, left), context);
                    Assert.IsTrue(UIntUtil.LessThanOrEqual(prefix, right, left), context);

                    right[index] = HighBit;
                    left[index] = HighBit + 1u;
                    Assert.AreEqual(matching + 31u, UIntUtil.MatchBits(prefix, left, right), context);

                    left[index] = left[0] = right[0] = HighBit;
                }
            }
        }

        [TestMethod]
        public void MatchBitsTest() {
            Random random = new(1234);

            for (int length = 1; length <= 36; length++) {
                for (int i = 0; i < 40; i++) {
                    UInt32[] bits = UIntUtil.Random(random, length, random.Next(length * UIntUtil.UInt32Bits + 1));
                    UInt32[] bits_swapbit = (UInt32[])bits.Clone();

                    int idx1 = random.Next(length), idx2 = random.Next(UIntUtil.UInt32Bits);
                    int swapbit = (length - 1 - idx1) * UIntUtil.UInt32Bits + (UIntUtil.UInt32Bits - 1 - idx2);

                    bits_swapbit[idx1] ^= 1u << idx2;

                    Assert.AreEqual((uint)swapbit, UIntUtil.MatchBits((uint)length, bits, bits_swapbit));
                }
            }
        }
    }
}
