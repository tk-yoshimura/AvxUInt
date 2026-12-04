using AvxUInt;
using System.Runtime.Intrinsics.X86;

namespace AvxUIntTest {
    [TestClass]
    public class CreateTests {
        [TestMethod]
        public void LimbArithmeticRequiresAvx2Test() {
            uint[] limbs = [42u];
            if (Avx2.IsSupported) {
                Assert.AreEqual(1u, UIntUtil.Digits(limbs));
                return;
            }

            TypeInitializationException error =
                Assert.ThrowsExactly<TypeInitializationException>(() => UIntUtil.Digits(limbs));
            Assert.IsInstanceOfType<PlatformNotSupportedException>(error.InnerException);
        }

        [TestMethod]
        public void RandomLimbGenerationRespectsTheBitCapacityTest() {
            Random random = new(1234);
            CollectionAssert.AreEqual(new uint[2], UIntUtil.Random(random, 2, 0));
            uint[] partial = UIntUtil.Random(random, 2, 63);
            Assert.AreEqual(2, partial.Length);
            Assert.AreEqual(0u, partial[1] >> 31);
            Assert.AreEqual(2, UIntUtil.Random(random, 2, 64).Length);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UIntUtil.Random(random, 2, 65));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UIntUtil.Random(random, 2, 96));
        }

        [TestMethod]
        public void InvalidWidthsFailTypeInitializationTest() {
            var tooShort = Assert.ThrowsExactly<TypeInitializationException>(() => { _ = BigUInt<BelowMinimum>.Length; });
            var tooLong = Assert.ThrowsExactly<TypeInitializationException>(() => { _ = BigUInt<AboveMaximum>.Length; });

            Assert.IsInstanceOfType(tooShort.InnerException, typeof(ArgumentOutOfRangeException));
            Assert.IsInstanceOfType(tooLong.InnerException, typeof(ArgumentOutOfRangeException));
        }

        [TestMethod]
        public void ReadOnlyListConstructorRejectsMismatchedLengthTest() {
            IReadOnlyList<uint> limbs = Array.AsReadOnly(new uint[] { 1u, 2u, 3u });
            Assert.ThrowsExactly<ArgumentException>(() => { _ = new BigUInt<N4>(limbs); });
        }

        [TestMethod]
        public void FullValuesHaveIndependentLimbBuffersTest() {
            BigUInt<Pow2.N128> first = BigUInt<Pow2.N128>.Full, second = BigUInt<Pow2.N128>.Full;

            Assert.AreSame(first, BigUInt<Pow2.N128>.LeftBlockShift(first, 1, enable_clone: false));
            Assert.AreEqual(0u, first[0]);
            Assert.AreEqual(uint.MaxValue, first[BigUInt<Pow2.N128>.Length - 1]);
            Assert.IsTrue(second.IsFull);
            Assert.IsTrue(BigUInt<Pow2.N128>.Full.IsFull);
        }

        private readonly struct BelowMinimum : IConstant {
            public int Value => 3;
        }

        private readonly struct AboveMaximum : IConstant {
            public int Value => default(MaxLength).Value + 1;
        }

        [TestMethod]
        public void CreateTest() {
            UInt32[] value1 = new UInt32[] { 0x1234u, 0x5678u, 0x9ABCu, 0xDEF0u };
            UInt32[] value2 = new UInt32[] { 0x3478u, 0xFEDCu, 0x2341u, 0x6785u, 0xABC9u, 0xEF0Du };
            UInt32[] value3 = new UInt32[] { ~0u, ~0u, ~0u, ~0u, ~0u, ~0u };
            UInt32[] value4 = new UInt32[] { ~0u, ~0u, ~0u, ~0u - 1, ~0u, ~0u };

            BigUInt<Pow2.N4> n1 = new();
            BigUInt<Pow2.N4> n2 = new(2u);
            BigUInt<Pow2.N4> n3 = new(0x12345678ABCDEFul);
            BigUInt<Pow2.N4> n4 = new(value1, enable_clone: true);
            BigUInt<Pow2.N4> n5 = 2u;
            BigUInt<Pow2.N4> n6 = 0x12345678ABCDEFul;
            BigUInt<Pow2.N4> n7 = new(Array.AsReadOnly(value1));
            BigUInt<Pow2.N4> n8 = new(value2, -2);
            BigUInt<Pow2.N4> n9 = new(Array.AsReadOnly(value2), -2, carry: false);
            BigUInt<Pow2.N4> n10 = new(Array.AsReadOnly(value2), -2, carry: true);
            BigUInt<Pow2.N4> n11 = new(Array.AsReadOnly(value2), -3, carry: false);
            BigUInt<Pow2.N4> n12 = new(Array.AsReadOnly(value2), -3, carry: true);
            BigUInt<Pow2.N4> n13 = new(value1, 0);
            BigUInt<Pow2.N8> n14 = new(value1, 1);
            BigUInt<Pow2.N8> n15 = new(value1, 0);
            BigUInt<Pow2.N4> n16 = new(Array.AsReadOnly(value3), -3, carry: true);
            BigUInt<Pow2.N4> n17 = new(Array.AsReadOnly(value3), -2, carry: false);
            BigUInt<Pow2.N4> n18 = new(Array.AsReadOnly(value4), -2, carry: true);

            value1[1] = 0xFFFFu;

            Console.WriteLine(n1);
            Console.WriteLine(n2);
            Console.WriteLine(n3);
            Console.WriteLine(n4);
            Console.WriteLine(n5);
            Console.WriteLine(n6);
            Console.WriteLine(n7);
            Console.WriteLine(n8);
            Console.WriteLine(n9);
            Console.WriteLine(n10);
            Console.WriteLine(n11);
            Console.WriteLine(n12);
            Console.WriteLine(n13);
            Console.WriteLine(n14);
            Console.WriteLine(n15);

            CollectionAssert.AreEqual(new UInt32[] { 0u, 0u, 0u, 0u }, n1.Value);
            CollectionAssert.AreEqual(new UInt32[] { 2u, 0u, 0u, 0u }, n2.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x78ABCDEFu, 0x123456u, 0u, 0u }, n3.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x1234u, 0x5678u, 0x9ABCu, 0xDEF0u }, n4.Value);
            CollectionAssert.AreEqual(new UInt32[] { 2u, 0u, 0u, 0u }, n5.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x78ABCDEFu, 0x123456u, 0u, 0u }, n6.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x1234u, 0x5678u, 0x9ABCu, 0xDEF0u }, n7.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x2341u, 0x6785u, 0xABC9u, 0xEF0Du }, n8.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x2341u, 0x6785u, 0xABC9u, 0xEF0Du }, n9.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x2342u, 0x6785u, 0xABC9u, 0xEF0Du }, n10.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x6785u, 0xABC9u, 0xEF0Du, 0u }, n11.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x6786u, 0xABC9u, 0xEF0Du, 0u }, n12.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x1234u, 0x5678u, 0x9ABCu, 0xDEF0u }, n13.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x0000u, 0x1234u, 0x5678u, 0x9ABCu, 0xDEF0u, 0x0000u, 0x0000u, 0x0000u }, n14.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0x1234u, 0x5678u, 0x9ABCu, 0xDEF0u, 0x0000u, 0x0000u, 0x0000u, 0x0000u }, n15.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0u, 0u, 0u, 1u }, n16.Value);
            CollectionAssert.AreEqual(new UInt32[] { ~0u, ~0u, ~0u, ~0u }, n17.Value);
            CollectionAssert.AreEqual(new UInt32[] { 0u, ~0u, ~0u, ~0u }, n18.Value);
        }

        [TestMethod]
        public void BadCreateTest() {
            UInt32[] value1 = new UInt32[] { 0x1234u, 0x5678u, 0x9ABCu };
            UInt32[] value2 = new UInt32[] { 0x3478u, 0xFEDCu, 0x2341u, 0x6785u, 0xABC9u, 0xEF0Du };
            UInt32[] value4 = new UInt32[] { ~0u, ~0u, ~0u, ~0u };
            UInt32[] value3 = new UInt32[] { ~0u, ~0u, ~0u, ~0u, ~0u, ~0u };

            Assert.ThrowsExactly<OverflowException>(() => {
                BigUInt<Pow2.N4> n = new(Array.AsReadOnly(value4), 0, carry: true);
            });

            Assert.ThrowsExactly<ArgumentException>(() => {
                BigUInt<Pow2.N4> n = new(value1, enable_clone: true);
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                BigUInt<Pow2.N4> n = new(value2, -1);
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                BigUInt<Pow2.N4> n = new(value2, 0);
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                BigUInt<Pow2.N4> n = new(value2, 1);
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                BigUInt<Pow2.N4> n = new(value1, 2);
            });

            Assert.ThrowsExactly<OverflowException>(() => {
                BigUInt<Pow2.N4> n = new(Array.AsReadOnly(value3), -2, carry: true);
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                BigUInt<Pow2.N4> n = new(Array.AsReadOnly(value3), -1, carry: true);
            });

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => {
                BigUInt<Pow2.N4> n = new(Array.AsReadOnly(value4), 1, carry: true);
            });
        }

        [TestMethod]
        public void MaxLengthTest() {
            Assert.AreEqual(default(MaxLength).Value, BigUInt<MaxLength>.Length);
            Assert.AreEqual(default(MaxLength).Value * 32, BigUInt<MaxLength>.Bits);
            Assert.AreEqual(default(MaxLength).Value * 32 * 30103L / 100000L - 4, BigUInt<MaxLength>.MaxDecimalDigits);
        }
    }
}
