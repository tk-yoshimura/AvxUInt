extern alias R2;

using System.Numerics;
using IConstant = R2::AvxUInt.IConstant;
using Pow2 = R2::AvxUInt.Pow2;

namespace AvxUIntMulSandbox {
    internal static class DivisionExperiment {
        internal static void Benchmark() {
            Console.WriteLine($"Median of {BenchmarkTiming.Samples} samples per operation");
            Console.WriteLine("Operation\tDividendWidth\tDivisorWidth\tShape\tNanoseconds\tBytes");
            BenchmarkWidth<Pow2.N8>();
            BenchmarkWidth<Pow2.N32>();
            BenchmarkWidth<Pow2.N128>();
            BenchmarkWidth<Pow2.N1024>();
            BenchmarkMixedWidths<Pow2.N128, Pow2.N32>();
            BenchmarkMixedWidths<Pow2.N1024, Pow2.N128>();
        }

        private static void BenchmarkWidth<N>() where N : struct, IConstant {
            int width = R2::AvxUInt.BigUInt<N>.Length;
            Random random = new(LimbData.Seed);
            uint[] dividend = LimbData.RandomLimbs(random, width);
            dividend[^1] |= 0x80000000u;

            uint[] close = LimbData.RandomLimbs(random, width);
            close[^1] |= 0x80000000u;
            (uint[] larger, uint[] smaller) = LimbData.ToBigInteger(dividend) >= LimbData.ToBigInteger(close)
                ? (dividend, close) : (close, dividend);
            uint[] shorter = LimbData.RandomLimbs(random, width / 2);
            uint[] small = LimbData.RandomLimbs(random, 3);
            uint[] powerOfTwo = new uint[width / 2 + 1];
            powerOfTwo[^1] = 1u;
            uint[] powerOfTwoBits = (uint[])powerOfTwo.Clone();
            powerOfTwoBits[^1] <<= 13;
            uint[] nearPowerOfTwo = (uint[])powerOfTwoBits.Clone();
            nearPowerOfTwo[0] = 1u;

            (string Shape, uint[] Left, uint[] Right)[] cases = [
                ("scalar", dividend, [1_000_000_007u]),
                ("close", larger, smaller),
                ("smaller", [42u], shorter),
                ("half", dividend, shorter), ("three", dividend, small),
                ("power-limb", dividend, powerOfTwo), ("power-bits", dividend, powerOfTwoBits),
                ("near-power", dividend, nearPowerOfTwo),
            ];
            foreach ((string shape, uint[] left, uint[] right) in cases) {
                var a = new R2::AvxUInt.BigUInt<N>(left, offset: 0);
                var b = new R2::AvxUInt.BigUInt<N>(right, offset: 0);
                BenchmarkCase(width, width, shape, left, right, () => a / b, () => a % b,
                    () => R2::AvxUInt.BigUInt<N>.DivRem(a, b), q => q, r => r);
            }
        }

        private static void BenchmarkMixedWidths<M, N>() where M : struct, IConstant where N : struct, IConstant {
            int width = R2::AvxUInt.BigUInt<M>.Length, divisorWidth = R2::AvxUInt.BigUInt<N>.Length;
            Random random = new(LimbData.Seed);
            uint[] left = LimbData.RandomLimbs(random, width);
            uint[] dense = LimbData.RandomLimbs(random, divisorWidth);
            uint[] power = new uint[divisorWidth];
            power[^1] = 1u << 13;
            var a = new R2::AvxUInt.BigUInt<M>(left, enable_clone: false);
            foreach ((string shape, uint[] right) in new[] { ("mixed", dense), ("mixed-power", power) }) {
                var b = new R2::AvxUInt.BigUInt<N>(right, enable_clone: false);
                BenchmarkCase(width, divisorWidth, shape, left, right, () => R2::AvxUInt.BigUInt<N>.Div(a, b),
                    () => R2::AvxUInt.BigUInt<N>.Rem(a, b), () => R2::AvxUInt.BigUInt<N>.DivRem(a, b), q => q, r => r);
            }
        }

        private static void BenchmarkCase<Q, R>(int width, int divisorWidth, string shape, uint[] left, uint[] right,
            Func<Q> divide, Func<R> remainder, Func<(Q Quotient, R Remainder)> divRem, Func<Q, BigInteger> quotientValue,
            Func<R, BigInteger> remainderValue) {
            BigInteger expected = BigInteger.DivRem(LimbData.ToBigInteger(left), LimbData.ToBigInteger(right), out BigInteger residual);
            (Q quotient, R rest) = divRem();
            if (quotientValue(quotient) != expected || remainderValue(rest) != residual ||
                quotientValue(divide()) != expected || remainderValue(remainder()) != residual) {
                throw new InvalidOperationException($"Division failed for {shape}, widths {width} and {divisorWidth}.");
            }

            Print("Div", BenchmarkTiming.Measure(divide));
            Print("Rem", BenchmarkTiming.Measure(remainder));
            Print("DivRem", BenchmarkTiming.Measure(divRem));

            void Print(string operation, (double Nanoseconds, double Bytes) result) {
                Console.WriteLine(FormattableString.Invariant(
                    $"{operation}\t{width}\t{divisorWidth}\t{shape}\t{result.Nanoseconds:F1}\t{result.Bytes:F1}"));
            }
        }
    }
}
