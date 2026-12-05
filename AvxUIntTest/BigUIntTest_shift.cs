using AvxUInt;
using System.Numerics;

namespace AvxUIntTest {
    public static class ShiftTests<N> where N : struct, IConstant {
        public static void LeftShiftTest() {
            Random random = new(1234);

            BigInteger maxn = BigUInt<N>.Full;

            for (int sft = 0; sft <= BigUInt<N>.Bits + 128; sft++) {
                UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, BigUInt<N>.Bits - sft);

                BigUInt<N> v = new(bits, enable_clone: false);
                BigInteger bi = v;

                BigUInt<N> v_sft = v << sft;
                BigInteger bi_sft = bi << sft;

                BigUInt<N> v_sft_uncheckoverflow = BigUInt<N>.LeftShift(v, sft, check_overflow: false);
                BigInteger bi_sft_uncheckoverflow = (bi << sft) & maxn;

                Console.WriteLine(sft);
                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(v_sft.ToHexcode());
                Assert.AreEqual(bi_sft, v_sft);
                Assert.AreEqual(bi_sft_uncheckoverflow, v_sft_uncheckoverflow);

                Console.Write("\n");
            }
            {
                BigUInt<N> v = new(1u);

                Assert.ThrowsExactly<OverflowException>(() => {
                    BigUInt<N> v_sft = BigUInt<N>.LeftShift(v, BigUInt<N>.Bits, check_overflow: true);
                });
                Assert.AreEqual(BigUInt<N>.Zero, BigUInt<N>.LeftShift(v, BigUInt<N>.Bits, check_overflow: false));
            }
        }

        public static void RightShiftTest() {
            Random random = new(1234);

            UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, BigUInt<N>.Bits);

            BigUInt<N> v = new(bits, enable_clone: false);
            BigInteger bi = v;

            for (int sft = 0; sft <= BigUInt<N>.Bits + 128; sft++) {
                BigUInt<N> v_sft = v >> sft;
                BigInteger bi_sft = bi >> sft;

                Console.WriteLine(sft);
                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(v_sft.ToHexcode());
                Assert.AreEqual(bi_sft, v_sft);

                Console.Write("\n");
            }
        }

        public static void LeftBlockShiftTest() {
            Random random = new(1234);

            BigInteger maxn = BigUInt<N>.Full;

            for (int sft = 0; sft <= BigUInt<N>.Length + 4; sft++) {
                UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, BigUInt<N>.Bits - sft * UIntUtil.UInt32Bits);

                BigUInt<N> v = new(bits, enable_clone: false);
                BigInteger bi = v;

                BigUInt<N> v_sft = BigUInt<N>.LeftBlockShift(v, sft);
                BigInteger bi_sft = bi << (sft * UIntUtil.UInt32Bits);

                BigUInt<N> v_sft_uncheckoverflow = BigUInt<N>.LeftBlockShift(v, sft, check_overflow: false);
                BigInteger bi_sft_uncheckoverflow = (bi << (sft * UIntUtil.UInt32Bits)) & maxn;

                Console.WriteLine(sft);
                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(v_sft.ToHexcode());
                Assert.AreEqual(bi_sft, v_sft);
                Assert.AreEqual(bi_sft_uncheckoverflow, v_sft_uncheckoverflow);

                Console.Write("\n");
            }

            {
                BigUInt<N> v = new(0x12345678u);

                Assert.ThrowsExactly<OverflowException>(() => {
                    BigUInt<N> v_sft = BigUInt<N>.LeftBlockShift(v, BigUInt<N>.Length, check_overflow: true);
                });

                Assert.AreEqual(BigUInt<N>.Zero, BigUInt<N>.LeftBlockShift(v, BigUInt<N>.Length, check_overflow: false));
            }
        }

        public static void RightBlockShiftTest() {
            Random random = new(1234);

            UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, BigUInt<N>.Bits);

            BigUInt<N> v = new(bits, enable_clone: false);
            BigInteger bi = v;

            for (int sft = 0; sft <= BigUInt<N>.Length + 4; sft++) {
                BigUInt<N> v_sft = BigUInt<N>.RightBlockShift(v, sft);
                BigInteger bi_sft = bi >> (sft * UIntUtil.UInt32Bits);

                Console.WriteLine(sft);
                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(v_sft.ToHexcode());
                Assert.AreEqual(bi_sft, v_sft);

                Console.Write("\n");
            }
        }

        public static void RightRoundShiftTest() {
            Random random = new(1234);

            UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, BigUInt<N>.Bits);

            BigUInt<N> v = new(bits, enable_clone: false);
            BigInteger bi = v;

            for (int sft = 0; sft <= BigUInt<N>.Bits + 4; sft++) {
                BigUInt<N> v_sft = BigUInt<N>.RightRoundShift(v, sft);
                BigInteger bi_sft;
                if (sft >= 1) {
                    bi_sft = bi >> (sft - 1);
                    if ((bi_sft & 1) > 0) {
                        bi_sft >>= 1;
                        bi_sft++;
                    }
                    else {
                        bi_sft >>= 1;
                    }
                }
                else {
                    bi_sft = bi;
                }

                Console.WriteLine(sft);
                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(v_sft.ToHexcode());
                Assert.AreEqual(bi_sft, v_sft);

                Console.Write("\n");
            }
        }

        public static void RightRoundBlockShiftTest() {
            Random random = new(1234);

            UInt32[] bits = UIntUtil.Random(random, BigUInt<N>.Length, BigUInt<N>.Bits);

            BigUInt<N> v = new(bits, enable_clone: false);
            BigInteger bi = v;

            for (int sft = 0; sft <= BigUInt<N>.Length + 4; sft++) {
                BigUInt<N> v_sft = BigUInt<N>.RightRoundBlockShift(v, sft);
                BigInteger bi_sft;
                if (sft >= 1) {
                    bi_sft = bi >> (sft * UIntUtil.UInt32Bits - 1);
                    if ((bi_sft & 1) > 0) {
                        bi_sft >>= 1;
                        bi_sft++;
                    }
                    else {
                        bi_sft >>= 1;
                    }
                }
                else {
                    bi_sft = bi;
                }

                Console.WriteLine(sft);
                Console.WriteLine(v.ToHexcode());
                Console.WriteLine(v_sft.ToHexcode());
                Assert.AreEqual(bi_sft, v_sft);

                Console.Write("\n");
            }
        }
    }

    [TestClass]
    public class ShiftTests {
        [TestMethod]
        public void InPlaceShiftsCoverWholeBlocksRoundingAndDiscardedLimbsTest() {
            BigUInt<N65> original = BigUInt<N65>.Full;
            int length = BigUInt<N65>.Length, width = BigUInt<N65>.Bits;
            BigInteger expected = original;

            foreach (int blocks in new[] { 0, 1, 8, 16, 32, length - 1, length, length + 1 }) {
                int bits = blocks * 32;
                BigInteger rounded = bits == 0 ? expected : (expected + (BigInteger.One << (bits - 1))) >> bits;
                BigUInt<N65> left = original.Copy(), right = original.Copy(), round = original.Copy();

                Assert.AreSame(left, BigUInt<N65>.LeftBlockShift(left, blocks, enable_clone: false));
                Assert.AreSame(right, BigUInt<N65>.RightBlockShift(right, blocks, enable_clone: false));
                Assert.AreSame(round, BigUInt<N65>.RightRoundBlockShift(round, blocks, enable_clone: false));
                Assert.AreEqual((expected << bits) & expected, (BigInteger)left);
                Assert.AreEqual(expected >> bits, (BigInteger)right);
                Assert.AreEqual(rounded, (BigInteger)round);
            }

            foreach (int bits in new[] { 0, 1, 31, 32, width, width + 1 }) {
                BigUInt<N65> round = original.Copy(), right = original.Copy(), left = original.Copy(), masked = original.Copy();
                BigInteger rounded = bits == 0 ? expected : (expected + (BigInteger.One << (bits - 1))) >> bits;
                Assert.AreSame(round, BigUInt<N65>.RightRoundShift(round, bits, enable_clone: false));
                Assert.AreSame(right, BigUInt<N65>.RightShift(right, bits, enable_clone: false));
                Assert.AreSame(left, BigUInt<N65>.LeftShift(left, bits, enable_clone: false));
                Assert.AreSame(masked, BigUInt<N65>.ZerosetLowerBit(masked, (uint)bits, enable_clone: false));
                Assert.AreEqual(rounded, (BigInteger)round);
                Assert.AreEqual(expected >> bits, (BigInteger)right);
                Assert.AreEqual((expected << bits) & expected, (BigInteger)left);
                Assert.AreEqual((expected >> bits) << bits, (BigInteger)masked);
            }

            BigUInt<N65> one = new(1u), zero = BigUInt<N65>.Zero;
            Assert.AreSame(one, BigUInt<N65>.LeftShift(one, width - 1, check_overflow: true, enable_clone: false));
            Assert.AreEqual(BigInteger.One << (width - 1), (BigInteger)one);
            Assert.ThrowsExactly<OverflowException>(() => BigUInt<N65>.LeftShift(one, 1, check_overflow: true, enable_clone: false));
            Assert.AreSame(zero, BigUInt<N65>.LeftBlockShift(zero, length, check_overflow: true, enable_clone: false));
            Assert.IsTrue(zero.IsZero);

            BigUInt<N65> roundDown = new(1u), roundDownBlock = new(0x7FFFFFFFu);
            Assert.AreSame(roundDown, BigUInt<N65>.RightRoundShift(roundDown, 2, enable_clone: false));
            Assert.AreSame(roundDownBlock, BigUInt<N65>.RightRoundBlockShift(roundDownBlock, 1, enable_clone: false));
            Assert.IsTrue(roundDown.IsZero);
            Assert.IsTrue(roundDownBlock.IsZero);
        }

        [TestMethod]
        public void NonAlignedShiftsMatchBigIntegerAtVectorAndWidthBoundariesTest() {
            Verify<N8>();
            Verify<N65>();
            Verify<Pow2.N256>();

            static void Verify<N>() where N : struct, IConstant {
                int length = BigUInt<N>.Length, width = BigUInt<N>.Bits;
                uint[] limbs = new uint[length];
                for (int i = 0; i < length; i++) {
                    limbs[i] = 0x8A7309D5u ^ ((uint)i * 31u);
                }
                BigUInt<N> input = new(limbs, enable_clone: false);
                BigInteger original = input, mask = (BigInteger.One << width) - 1;

                int[] activeWidths = [.. Enumerable.Range(1, 24), 32, 33, length];
                foreach (int active in activeWidths.Where(count => count <= length).Distinct()) {
                    foreach (int remainder in new[] { 1, 11, 31 }) {
                        int bits = (length - active) * 32 + remainder;
                        BigUInt<N> left = input << bits, right = input >> bits;
                        Assert.AreEqual((original << bits) & mask, (BigInteger)left);
                        Assert.AreEqual(original >> bits, (BigInteger)right);
                        Assert.AreNotSame(input, left);
                        Assert.AreNotSame(input, right);

                        BigUInt<N> leftInPlace = input.Copy(), rightInPlace = input.Copy();
                        Assert.AreSame(leftInPlace, BigUInt<N>.LeftShift(leftInPlace, bits, enable_clone: false));
                        Assert.AreSame(rightInPlace, BigUInt<N>.RightShift(rightInPlace, bits, enable_clone: false));
                        Assert.AreEqual(left, leftInPlace);
                        Assert.AreEqual(right, rightInPlace);
                    }
                }

                Assert.IsTrue((input << int.MaxValue).IsZero);
                Assert.IsTrue((input >> int.MaxValue).IsZero);
                Assert.AreEqual(original, (BigInteger)input);
            }
        }

        [TestMethod]
        public void RoundedShiftsAndLowerMasksPreserveFixedWidthBoundariesTest() {
            BigUInt<N65> input = BigUInt<N65>.Full;
            int width = BigUInt<N65>.Bits;
            BigInteger original = input;
            foreach (int bits in new[] { 0, 1, 31, 32, 33, 255, 256, 257, width - 1, width, width + 1 }) {
                BigInteger rounded = bits == 0 ? original : (original + (BigInteger.One << (bits - 1))) >> bits;
                BigInteger masked = (original >> bits) << bits;
                Assert.AreEqual(rounded, (BigInteger)BigUInt<N65>.RightRoundShift(input, bits));
                Assert.AreEqual(masked, (BigInteger)BigUInt<N65>.ZerosetLowerBit(input, (uint)bits));
                if (bits % 32 == 0) {
                    Assert.AreEqual(rounded, (BigInteger)BigUInt<N65>.RightRoundBlockShift(input, bits / 32));
                }
            }
            Assert.IsTrue(BigUInt<N65>.RightRoundShift(input, int.MaxValue).IsZero);
            Assert.IsTrue(BigUInt<N65>.RightRoundBlockShift(input, int.MaxValue).IsZero);
            Assert.IsTrue(BigUInt<N65>.ZerosetLowerBit(input, uint.MaxValue).IsZero);
            Assert.IsTrue(input.IsFull);
        }

        [TestMethod]
        public void BlockShiftsAgreeWithBigIntegerAtCopyAndOverflowBoundariesTest() {
            int length = BigUInt<N65>.Length;
            uint[] limbs = new uint[length];
            for (int i = 0; i < length; i++) {
                limbs[i] = (uint)i + 1u;
            }
            BigUInt<N65> input = new(limbs, enable_clone: false);
            BigInteger original = input, mask = (BigInteger.One << BigUInt<N65>.Bits) - 1;

            foreach (int blocks in new[] { 0, 1, 7, 8, 9, 32, length - 1, length, length + 1 }) {
                int bits = blocks * 32;
                BigUInt<N65> left = BigUInt<N65>.LeftBlockShift(input, blocks);
                BigUInt<N65> right = BigUInt<N65>.RightBlockShift(input, blocks);
                Assert.AreEqual((original << bits) & mask, (BigInteger)left);
                Assert.AreEqual(original >> bits, (BigInteger)right);
                Assert.AreEqual(left, input << bits);
                Assert.AreEqual(right, input >> bits);
                Assert.AreNotSame(input, left);
                Assert.AreNotSame(input, right);
                Assert.AreEqual(original, (BigInteger)input);
            }

            BigUInt<N65> one = new(1u), zero = BigUInt<N65>.Zero;
            Assert.AreEqual(BigInteger.One << ((length - 1) * 32), (BigInteger)BigUInt<N65>.LeftBlockShift(one, length - 1, check_overflow: true));
            Assert.IsTrue(BigUInt<N65>.LeftBlockShift(zero, length, check_overflow: true).IsZero);
            Assert.ThrowsExactly<OverflowException>(() => BigUInt<N65>.LeftBlockShift(zero, length + 1, check_overflow: true));
            Assert.ThrowsExactly<OverflowException>(() => BigUInt<N65>.LeftBlockShift(one, length, check_overflow: true, enable_clone: false));
            Assert.AreEqual(BigInteger.One, (BigInteger)one);
        }

        [TestMethod]
        public void ShiftAndMaskRespectCloneOptionTest() {
            (string Name, ulong Input, ulong Expected, Func<BigUInt<N4>, bool, BigUInt<N4>> Apply)[] cases = [
                ("LeftShift", 3u, 24u, (n, clone) => BigUInt<N4>.LeftShift(n, 3, enable_clone: clone)),
                ("RightShift", 15u, 7u, (n, clone) => BigUInt<N4>.RightShift(n, 1, enable_clone: clone)),
                ("LeftBlockShift", 3u, 3ul << 32,
                    (n, clone) => BigUInt<N4>.LeftBlockShift(n, 1, enable_clone: clone)),
                ("RightBlockShift", (3ul << 32) + 7u, 3u,
                    (n, clone) => BigUInt<N4>.RightBlockShift(n, 1, enable_clone: clone)),
                ("RightRoundShift", 15u, 8u, (n, clone) => BigUInt<N4>.RightRoundShift(n, 1, enable_clone: clone)),
                ("RightRoundBlockShift", (3ul << 32) + (1ul << 31), 4u,
                    (n, clone) => BigUInt<N4>.RightRoundBlockShift(n, 1, enable_clone: clone)),
                ("ZerosetLowerBit", 15u, 8u, (n, clone) => BigUInt<N4>.ZerosetLowerBit(n, 3, enable_clone: clone)),
            ];

            foreach (var test in cases) {
                BigUInt<N4> input = new(test.Input);
                BigUInt<N4> expected = new(test.Expected);
                BigUInt<N4> copy = test.Apply(input, true);

                Assert.AreNotSame(input, copy, test.Name);
                Assert.AreEqual(expected, copy, test.Name);
                Assert.AreEqual(new BigUInt<N4>(test.Input), input, test.Name);

                Assert.AreSame(input, test.Apply(input, false), test.Name);
                Assert.AreEqual(expected, input, test.Name);
            }
        }

        [TestMethod]
        public void CheckedLeftShiftDistinguishesLastFittingBitFromOverflowTest() {
            BigUInt<N4> input = new(3u);
            int fittingShift = BigUInt<N4>.Bits - 2;

            Assert.AreEqual(new BigInteger(3) << fittingShift,
                (BigInteger)BigUInt<N4>.LeftShift(input, fittingShift, check_overflow: true));
            Assert.ThrowsExactly<OverflowException>(() => {
                _ = BigUInt<N4>.LeftShift(input, fittingShift + 1, check_overflow: true);
            });
            Assert.AreEqual(new BigUInt<N4>(3u), input);
        }

        [TestMethod]
        public void LeftShiftTest() {
            ShiftTests<N4>.LeftShiftTest();
            ShiftTests<N5>.LeftShiftTest();
            ShiftTests<N6>.LeftShiftTest();
            ShiftTests<N7>.LeftShiftTest();
            ShiftTests<N8>.LeftShiftTest();
            ShiftTests<N9>.LeftShiftTest();
            ShiftTests<N10>.LeftShiftTest();
            ShiftTests<N11>.LeftShiftTest();
            ShiftTests<N12>.LeftShiftTest();
            ShiftTests<N13>.LeftShiftTest();
            ShiftTests<N14>.LeftShiftTest();
            ShiftTests<N15>.LeftShiftTest();
            ShiftTests<N16>.LeftShiftTest();
            ShiftTests<N17>.LeftShiftTest();
            ShiftTests<N18>.LeftShiftTest();
            ShiftTests<N19>.LeftShiftTest();
            ShiftTests<N20>.LeftShiftTest();
            ShiftTests<N21>.LeftShiftTest();
            ShiftTests<N22>.LeftShiftTest();
            ShiftTests<N23>.LeftShiftTest();
            ShiftTests<N24>.LeftShiftTest();
            ShiftTests<N25>.LeftShiftTest();
            ShiftTests<N31>.LeftShiftTest();
            ShiftTests<N32>.LeftShiftTest();
            ShiftTests<N33>.LeftShiftTest();
            ShiftTests<N47>.LeftShiftTest();
            ShiftTests<N48>.LeftShiftTest();
            ShiftTests<N50>.LeftShiftTest();
            ShiftTests<N53>.LeftShiftTest();
            ShiftTests<N56>.LeftShiftTest();
            ShiftTests<N59>.LeftShiftTest();
            ShiftTests<N63>.LeftShiftTest();
            ShiftTests<N64>.LeftShiftTest();
            ShiftTests<N65>.LeftShiftTest();
        }

        [TestMethod]
        public void RightShiftTest() {
            ShiftTests<N4>.RightShiftTest();
            ShiftTests<N5>.RightShiftTest();
            ShiftTests<N6>.RightShiftTest();
            ShiftTests<N7>.RightShiftTest();
            ShiftTests<N8>.RightShiftTest();
            ShiftTests<N9>.RightShiftTest();
            ShiftTests<N10>.RightShiftTest();
            ShiftTests<N11>.RightShiftTest();
            ShiftTests<N12>.RightShiftTest();
            ShiftTests<N13>.RightShiftTest();
            ShiftTests<N14>.RightShiftTest();
            ShiftTests<N15>.RightShiftTest();
            ShiftTests<N16>.RightShiftTest();
            ShiftTests<N17>.RightShiftTest();
            ShiftTests<N18>.RightShiftTest();
            ShiftTests<N19>.RightShiftTest();
            ShiftTests<N20>.RightShiftTest();
            ShiftTests<N21>.RightShiftTest();
            ShiftTests<N22>.RightShiftTest();
            ShiftTests<N23>.RightShiftTest();
            ShiftTests<N24>.RightShiftTest();
            ShiftTests<N25>.RightShiftTest();
            ShiftTests<N31>.RightShiftTest();
            ShiftTests<N32>.RightShiftTest();
            ShiftTests<N33>.RightShiftTest();
            ShiftTests<N47>.RightShiftTest();
            ShiftTests<N48>.RightShiftTest();
            ShiftTests<N50>.RightShiftTest();
            ShiftTests<N53>.RightShiftTest();
            ShiftTests<N56>.RightShiftTest();
            ShiftTests<N59>.RightShiftTest();
            ShiftTests<N63>.RightShiftTest();
            ShiftTests<N64>.RightShiftTest();
            ShiftTests<N65>.RightShiftTest();
        }

        [TestMethod]
        public void LeftBlockShiftTest() {
            ShiftTests<N4>.LeftBlockShiftTest();
            ShiftTests<N5>.LeftBlockShiftTest();
            ShiftTests<N6>.LeftBlockShiftTest();
            ShiftTests<N7>.LeftBlockShiftTest();
            ShiftTests<N8>.LeftBlockShiftTest();
            ShiftTests<N9>.LeftBlockShiftTest();
            ShiftTests<N10>.LeftBlockShiftTest();
            ShiftTests<N11>.LeftBlockShiftTest();
            ShiftTests<N12>.LeftBlockShiftTest();
            ShiftTests<N13>.LeftBlockShiftTest();
            ShiftTests<N14>.LeftBlockShiftTest();
            ShiftTests<N15>.LeftBlockShiftTest();
            ShiftTests<N16>.LeftBlockShiftTest();
            ShiftTests<N17>.LeftBlockShiftTest();
            ShiftTests<N18>.LeftBlockShiftTest();
            ShiftTests<N19>.LeftBlockShiftTest();
            ShiftTests<N20>.LeftBlockShiftTest();
            ShiftTests<N21>.LeftBlockShiftTest();
            ShiftTests<N22>.LeftBlockShiftTest();
            ShiftTests<N23>.LeftBlockShiftTest();
            ShiftTests<N24>.LeftBlockShiftTest();
            ShiftTests<N25>.LeftBlockShiftTest();
            ShiftTests<N31>.LeftBlockShiftTest();
            ShiftTests<N32>.LeftBlockShiftTest();
            ShiftTests<N33>.LeftBlockShiftTest();
            ShiftTests<N47>.LeftBlockShiftTest();
            ShiftTests<N48>.LeftBlockShiftTest();
            ShiftTests<N50>.LeftBlockShiftTest();
            ShiftTests<N53>.LeftBlockShiftTest();
            ShiftTests<N56>.LeftBlockShiftTest();
            ShiftTests<N59>.LeftBlockShiftTest();
            ShiftTests<N63>.LeftBlockShiftTest();
            ShiftTests<N64>.LeftBlockShiftTest();
            ShiftTests<N65>.LeftBlockShiftTest();
        }

        [TestMethod]
        public void RightBlockShiftTest() {
            ShiftTests<N4>.RightBlockShiftTest();
            ShiftTests<N5>.RightBlockShiftTest();
            ShiftTests<N6>.RightBlockShiftTest();
            ShiftTests<N7>.RightBlockShiftTest();
            ShiftTests<N8>.RightBlockShiftTest();
            ShiftTests<N9>.RightBlockShiftTest();
            ShiftTests<N10>.RightBlockShiftTest();
            ShiftTests<N11>.RightBlockShiftTest();
            ShiftTests<N12>.RightBlockShiftTest();
            ShiftTests<N13>.RightBlockShiftTest();
            ShiftTests<N14>.RightBlockShiftTest();
            ShiftTests<N15>.RightBlockShiftTest();
            ShiftTests<N16>.RightBlockShiftTest();
            ShiftTests<N17>.RightBlockShiftTest();
            ShiftTests<N18>.RightBlockShiftTest();
            ShiftTests<N19>.RightBlockShiftTest();
            ShiftTests<N20>.RightBlockShiftTest();
            ShiftTests<N21>.RightBlockShiftTest();
            ShiftTests<N22>.RightBlockShiftTest();
            ShiftTests<N23>.RightBlockShiftTest();
            ShiftTests<N24>.RightBlockShiftTest();
            ShiftTests<N25>.RightBlockShiftTest();
            ShiftTests<N31>.RightBlockShiftTest();
            ShiftTests<N32>.RightBlockShiftTest();
            ShiftTests<N33>.RightBlockShiftTest();
            ShiftTests<N47>.RightBlockShiftTest();
            ShiftTests<N48>.RightBlockShiftTest();
            ShiftTests<N50>.RightBlockShiftTest();
            ShiftTests<N53>.RightBlockShiftTest();
            ShiftTests<N56>.RightBlockShiftTest();
            ShiftTests<N59>.RightBlockShiftTest();
            ShiftTests<N63>.RightBlockShiftTest();
            ShiftTests<N64>.RightBlockShiftTest();
            ShiftTests<N65>.RightBlockShiftTest();
        }

        [TestMethod]
        public void RightRoundShiftTest() {
            ShiftTests<N4>.RightRoundShiftTest();
            ShiftTests<N5>.RightRoundShiftTest();
            ShiftTests<N6>.RightRoundShiftTest();
            ShiftTests<N7>.RightRoundShiftTest();
            ShiftTests<N8>.RightRoundShiftTest();
            ShiftTests<N9>.RightRoundShiftTest();
            ShiftTests<N10>.RightRoundShiftTest();
            ShiftTests<N11>.RightRoundShiftTest();
            ShiftTests<N12>.RightRoundShiftTest();
            ShiftTests<N13>.RightRoundShiftTest();
            ShiftTests<N14>.RightRoundShiftTest();
            ShiftTests<N15>.RightRoundShiftTest();
            ShiftTests<N16>.RightRoundShiftTest();
            ShiftTests<N17>.RightRoundShiftTest();
            ShiftTests<N18>.RightRoundShiftTest();
            ShiftTests<N19>.RightRoundShiftTest();
            ShiftTests<N20>.RightRoundShiftTest();
            ShiftTests<N21>.RightRoundShiftTest();
            ShiftTests<N22>.RightRoundShiftTest();
            ShiftTests<N23>.RightRoundShiftTest();
            ShiftTests<N24>.RightRoundShiftTest();
            ShiftTests<N25>.RightRoundShiftTest();
            ShiftTests<N31>.RightRoundShiftTest();
            ShiftTests<N32>.RightRoundShiftTest();
            ShiftTests<N33>.RightRoundShiftTest();
            ShiftTests<N47>.RightRoundShiftTest();
            ShiftTests<N48>.RightRoundShiftTest();
            ShiftTests<N50>.RightRoundShiftTest();
            ShiftTests<N53>.RightRoundShiftTest();
            ShiftTests<N56>.RightRoundShiftTest();
            ShiftTests<N59>.RightRoundShiftTest();
            ShiftTests<N63>.RightRoundShiftTest();
            ShiftTests<N64>.RightRoundShiftTest();
            ShiftTests<N65>.RightRoundShiftTest();
        }

        [TestMethod]
        public void RightRoundBlockShiftTest() {
            ShiftTests<N4>.RightRoundBlockShiftTest();
            ShiftTests<N5>.RightRoundBlockShiftTest();
            ShiftTests<N6>.RightRoundBlockShiftTest();
            ShiftTests<N7>.RightRoundBlockShiftTest();
            ShiftTests<N8>.RightRoundBlockShiftTest();
            ShiftTests<N9>.RightRoundBlockShiftTest();
            ShiftTests<N10>.RightRoundBlockShiftTest();
            ShiftTests<N11>.RightRoundBlockShiftTest();
            ShiftTests<N12>.RightRoundBlockShiftTest();
            ShiftTests<N13>.RightRoundBlockShiftTest();
            ShiftTests<N14>.RightRoundBlockShiftTest();
            ShiftTests<N15>.RightRoundBlockShiftTest();
            ShiftTests<N16>.RightRoundBlockShiftTest();
            ShiftTests<N17>.RightRoundBlockShiftTest();
            ShiftTests<N18>.RightRoundBlockShiftTest();
            ShiftTests<N19>.RightRoundBlockShiftTest();
            ShiftTests<N20>.RightRoundBlockShiftTest();
            ShiftTests<N21>.RightRoundBlockShiftTest();
            ShiftTests<N22>.RightRoundBlockShiftTest();
            ShiftTests<N23>.RightRoundBlockShiftTest();
            ShiftTests<N24>.RightRoundBlockShiftTest();
            ShiftTests<N25>.RightRoundBlockShiftTest();
            ShiftTests<N31>.RightRoundBlockShiftTest();
            ShiftTests<N32>.RightRoundBlockShiftTest();
            ShiftTests<N33>.RightRoundBlockShiftTest();
            ShiftTests<N47>.RightRoundBlockShiftTest();
            ShiftTests<N48>.RightRoundBlockShiftTest();
            ShiftTests<N50>.RightRoundBlockShiftTest();
            ShiftTests<N53>.RightRoundBlockShiftTest();
            ShiftTests<N56>.RightRoundBlockShiftTest();
            ShiftTests<N59>.RightRoundBlockShiftTest();
            ShiftTests<N63>.RightRoundBlockShiftTest();
            ShiftTests<N64>.RightRoundBlockShiftTest();
            ShiftTests<N65>.RightRoundBlockShiftTest();
        }
    }
}
