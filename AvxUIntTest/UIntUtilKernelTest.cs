using AvxUInt;
using System.Globalization;
using System.Numerics;
using System.Reflection;

namespace AvxUIntTest {
    [TestClass]
    public class UIntUtilKernelTests {
        [TestMethod]
        public void EmptyShiftedOperandsLeaveTheAccumulatorUnchangedTest() {
            uint[] initial = [uint.MaxValue, 7u, 0u, 9u];
            uint[] empty = [];

            foreach (string name in new[] { nameof(UIntUtil.Add), nameof(UIntUtil.Sub) }) {
                var operation = BindKernel<Action<uint, uint, uint[], uint[]>>(
                    name, typeof(uint), typeof(uint), typeof(uint[]), typeof(uint[]));
                uint[] accumulator = (uint[])initial.Clone();

                operation((uint)accumulator.Length, 0, accumulator, empty);
                CollectionAssert.AreEqual(initial, accumulator, name);
                operation(0, 0, empty, empty);
                Assert.ThrowsExactly<OverflowException>(() => operation(1, 0, empty, empty), name);
            }
        }

        [TestMethod]
        public void ShiftedArrayArithmeticRejectsInsufficientCapacityBeforeWritingTest() {
            const int length = 16;
            const int digits = 9;
            const int fittingOffset = length - digits;
            uint[] source = new uint[length];
            source[0] = 19u;
            source[7] = 7u;
            source[8] = 1u;
            BigInteger shiftedSource = (BigInteger)new BigUInt<Pow2.N16>(source, enable_clone: false) << (32 * fittingOffset);

            foreach (var (name, sign) in new[] { (nameof(UIntUtil.Add), 1), (nameof(UIntUtil.Sub), -1) }) {
                var operation = BindKernel<Action<uint, uint, uint[], uint[]>>(
                    name, typeof(uint), typeof(uint), typeof(uint[]), typeof(uint[]));
                BigUInt<Pow2.N16> initial = sign > 0 ? new(42u) : BigUInt<Pow2.N16>.Full;
                uint[] destination = [.. initial.Value];

                Assert.ThrowsExactly<OverflowException>(() => operation(fittingOffset + 1, digits, destination, source), name);
                CollectionAssert.AreEqual(initial.Value.ToArray(), destination, name);

                operation(fittingOffset, digits, destination, source);
                Assert.AreEqual((BigInteger)initial + sign * shiftedSource,
                    (BigInteger)new BigUInt<Pow2.N16>(destination, enable_clone: false), name);
            }
        }

        [TestMethod]
        public void DenominatorEstimateRoundsTheNormalizedPrefixUpTest() {
            var estimate = BindKernel<Func<uint, uint[], ulong>>("RoundDenom", typeof(uint), typeof(uint[]));
            BigInteger[] values = [
                BigInteger.Zero, BigInteger.One, 3, uint.MaxValue,
                BigInteger.One << 32, (BigInteger.One << 32) + 1, ulong.MaxValue,
                BigInteger.One << 95, (BigInteger.One << 95) + 1, (BigInteger.One << 96) - 1,
            ];

            foreach (BigInteger value in values) {
                uint[] limbs = [.. BigUInt<Pow2.N8>.Parse(value.ToString(CultureInfo.InvariantCulture)).Value];
                int bitLength = (int)value.GetBitLength();
                uint digits = (uint)((bitLength + 31) / 32);
                int shift = bitLength - 32;
                BigInteger expected = shift <= 0 ? value << -shift : (value + (BigInteger.One << shift) - 1) >> shift;

                Assert.AreEqual((ulong)expected, estimate(digits, limbs), $"denominator={value}");
            }
        }

        [TestMethod]
        public void LegacyDecimalParserHandlesZeroAndNineDigitChunkBoundariesTest() {
            var parse = BindKernel<Func<string, uint[]>>(typeof(BigUInt<Pow2.N8>), "ParseLegacyText", typeof(string));
            BigInteger radix = BigInteger.Pow(10, 9);
            BigInteger limit = BigInteger.One << BigUInt<Pow2.N8>.Bits;
            foreach (BigInteger value in new[] { BigInteger.Zero, radix - 1, radix, radix + 1, radix * radix + 7, limit - 1 }) {
                string digits = value.ToString(CultureInfo.InvariantCulture);
                Assert.AreEqual(value, (BigInteger)new BigUInt<Pow2.N8>(parse(digits), enable_clone: false));
                Assert.AreEqual(value, (BigInteger)new BigUInt<Pow2.N8>(parse("000" + digits), enable_clone: false));
            }
            Assert.ThrowsExactly<OverflowException>(() => parse(limit.ToString(CultureInfo.InvariantCulture)));
        }

        internal static T BindKernel<T>(string name, params Type[] parameterTypes) where T : Delegate =>
            BindKernel<T>(typeof(UIntUtil), name, parameterTypes);

        private static T BindKernel<T>(Type type, string name, params Type[] parameterTypes) where T : Delegate {
            MethodInfo method = type.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic, binder: null,
                types: parameterTypes, modifiers: null) ?? throw new MissingMethodException(type.FullName, name);
            return method.CreateDelegate<T>();
        }
    }
}
