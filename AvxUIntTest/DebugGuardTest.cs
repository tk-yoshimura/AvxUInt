#if DEBUG
using AvxUInt;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;
using System.Numerics;
using static AvxUIntTest.UIntUtilKernelTests;

namespace AvxUIntTest {
    [TestClass]
    public class DebugGuardTests {
        [TestMethod]
        public void ComparisonGuardsRejectALogicalLengthPastEitherOperandTest() {
            uint[] shortOperand = [7u], longOperand = [7u, 11u];
            const uint length = 2;

            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.Equal(length, shortOperand, longOperand));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.Equal(length, longOperand, shortOperand));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.LessThanOrEqual(length, shortOperand, longOperand));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.LessThanOrEqual(length, longOperand, shortOperand));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.GreaterThanOrEqual(length, shortOperand, longOperand));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.GreaterThanOrEqual(length, longOperand, shortOperand));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.MatchBits(length, shortOperand, longOperand));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.MatchBits(length, longOperand, shortOperand));

            Assert.IsTrue(UIntUtil.Equal(1, shortOperand, longOperand));
            Assert.AreEqual(32u, UIntUtil.MatchBits(1, shortOperand, longOperand));
        }

        [TestMethod]
        public void AdditionRejectsAnIncorrectPrecomputedLimbCountTest() {
            uint[] destination = [9u, 0u, 0u, 0u], source = [1u, 0u, 2u, 0u];

            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.Add(destination, source, 4));
            CollectionAssert.AreEqual(new uint[] { 9u, 0u, 0u, 0u }, destination);

            UIntUtil.Add(destination, source, 3);
            CollectionAssert.AreEqual(new uint[] { 10u, 0u, 2u, 0u }, destination);
        }

        [TestMethod]
        public void SubtractionRejectsAnIncorrectPrecomputedLimbCountTest() {
            var subtract = BindKernel<Action<uint, uint, uint[], uint[]>>(
                nameof(UIntUtil.Sub), typeof(uint), typeof(uint), typeof(uint[]), typeof(uint[]));
            uint[] original = [9u, 7u, 3u, 5u, 0u, 0u];
            uint[] destination = (uint[])original.Clone(), source = [1u, 0u, 2u, 0u, 0u, 0u];

            Assert.ThrowsExactly<ArgumentException>(() => subtract(1, 2, destination, source));
            Assert.ThrowsExactly<ArgumentException>(() => subtract(1, 4, destination, source));
            CollectionAssert.AreEqual(original, destination);

            subtract(1, 3, destination, source);
            CollectionAssert.AreEqual(new uint[] { 9u, 6u, 3u, 3u, 0u, 0u }, destination);
        }

        [TestMethod]
        public void FusedArithmeticRejectsAnIncorrectPrecomputedLimbCountTest() {
            uint[] initial = [5u, 0u, 0u, 0u, 0u, 0u, 1u, 0u];
            uint[] source = [3u, 7u, 11u, 0u, 0u, 0u, 0u, 0u];
            const uint smallFactor = 7u;
            const ulong wideFactor = (1ul << 32) + 3;
            BigInteger initialValue = ToBigInteger(initial), shiftedSource = ToBigInteger(source) << 32;

            foreach (var (name, sign) in new[] { (nameof(UIntUtil.Fma), 1), (nameof(UIntUtil.Fms), -1) }) {
                var oneLimb = BindKernel<Action<uint, uint, uint[], uint[], uint>>(
                    name, typeof(uint), typeof(uint), typeof(uint[]), typeof(uint[]), typeof(uint));
                var twoLimbs = BindKernel<Action<uint, uint, uint[], uint[], ulong>>(
                    name, typeof(uint), typeof(uint), typeof(uint[]), typeof(uint[]), typeof(ulong));
                uint[] destination = (uint[])initial.Clone();

                foreach (uint incorrectCount in new[] { 2u, 4u }) {
                    Assert.ThrowsExactly<ArgumentException>(() => oneLimb(1, incorrectCount, destination, source, smallFactor));
                    Assert.ThrowsExactly<ArgumentException>(() => twoLimbs(1, incorrectCount, destination, source, wideFactor));
                    CollectionAssert.AreEqual(initial, destination);
                }

                oneLimb(1, 3, destination, source, smallFactor);
                Assert.AreEqual(initialValue + sign * shiftedSource * smallFactor, ToBigInteger(destination));
                twoLimbs(1, 3, destination, source, wideFactor);
                Assert.AreEqual(initialValue + sign * shiftedSource * (smallFactor + wideFactor), ToBigInteger(destination));
            }
        }

        [TestMethod]
        public void DivisionRejectsAnIncorrectPrecomputedDenominatorLimbCountTest() {
            uint[] originalDividend = [5u, 4u, 3u, 15u, 3u, 1u, 0u, 0u];
            uint[] dividend = (uint[])originalDividend.Clone(), denominator = [7u, 11u, 13u, 17u, 0u, 0u, 0u, 0u];
            uint[] initialQuotient = [19u, 0u, 0u, 0u, 0u, 0u, 0u, 0u], quotient = (uint[])initialQuotient.Clone();

            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.DivRem(quotient, dividend, denominator, 3));
            Assert.ThrowsExactly<ArgumentException>(() => UIntUtil.DivRem(quotient, dividend, denominator, 5));
            CollectionAssert.AreEqual(originalDividend, dividend);
            CollectionAssert.AreEqual(initialQuotient, quotient);

            BigInteger expectedQuotient = BigInteger.DivRem(ToBigInteger(dividend), ToBigInteger(denominator), out BigInteger expectedRemainder);
            UIntUtil.DivRem(quotient, dividend, denominator, 4);
            Assert.AreEqual(expectedQuotient + 19, ToBigInteger(quotient));
            Assert.AreEqual(expectedRemainder, ToBigInteger(dividend));
        }

        [TestMethod, DoNotParallelize]
        public void DebugGuardTracesOnlyTheSuppliedFailureMessageTest() {
            const string failureMessage = "AvxUInt debug guard failure";
            using StringWriter trace = new();
            using TextWriterTraceListener listener = new(trace);
            Trace.Listeners.Add(listener);
            try {
                Debug<InvalidOperationException>.Assert(true, "Successful guard");
                Assert.ThrowsExactly<InvalidOperationException>(() => Debug<InvalidOperationException>.Assert(false));
                Assert.ThrowsExactly<InvalidOperationException>(() => Debug<InvalidOperationException>.Assert(false, failureMessage));
                listener.Flush();
                Assert.AreEqual(failureMessage, trace.ToString().Trim());
            }
            finally {
                Trace.Listeners.Remove(listener);
            }
        }

        private static BigInteger ToBigInteger(uint[] limbs) => new BigUInt<Pow2.N8>(limbs, enable_clone: false);
    }
}
#endif
