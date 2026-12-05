extern alias R2;

using System.Numerics;
using IConstant = R2::AvxUInt.IConstant;
using Pow2 = R2::AvxUInt.Pow2;

namespace AvxUIntMulSandbox {
    internal static class ConversionExperiment {
        internal static void Benchmark() {
            Console.WriteLine($"Median of {BenchmarkTiming.Samples} samples per operation");
            Console.WriteLine("Operation\tWidth\tDigits\tInput\tNanoseconds\tBytes");
            BenchmarkWidth<Pow2.N4>(1, 2, 3, 4);
            BenchmarkWidth<Pow2.N8>(5, 8);
            BenchmarkWidth<Pow2.N16>(9, 16);
            BenchmarkWidth<Pow2.N32>(31, 32);
            BenchmarkWidth<Pow2.N64>(64);
            BenchmarkWidth<Pow2.N128>(127, 128);
            BenchmarkWidth<Pow2.N256>(256);
            BenchmarkWidth<Pow2.N512>(511, 512);
            BenchmarkWidth<Pow2.N1024>(1024);
        }

        private static void BenchmarkWidth<N>(params int[] significantWidths) where N : struct, IConstant {
            int width = R2::AvxUInt.BigUInt<N>.Length;
            var full = R2::AvxUInt.BigUInt<N>.Full;
            if (!full.IsFull) {
                throw new InvalidOperationException($"Full did not fill all {width} limbs.");
            }
            Print("Full", width, width, "maximum", BenchmarkTiming.Measure(() => R2::AvxUInt.BigUInt<N>.Full));

            Random random = new(LimbData.Seed);
            foreach (int digits in significantWidths) {
                uint[] limbs = new uint[width];
                LimbData.RandomLimbs(random, digits).CopyTo(limbs, 0);
                BenchmarkFormat("dense", digits, limbs);
                Array.Fill(limbs, uint.MaxValue, 0, digits);
                BenchmarkFormat("maximum", digits, limbs);
            }

            void BenchmarkFormat(string input, int digits, uint[] limbs) {
                var value = new R2::AvxUInt.BigUInt<N>(limbs, enable_clone: false);
                BigInteger reference = LimbData.ToBigInteger(limbs);
                string expected = reference.ToString();
                if (!string.Equals(value.ToString(), expected, StringComparison.Ordinal)) {
                    throw new InvalidOperationException($"Decimal formatting failed for {input}, width {width}, digits {digits}.");
                }
                Print("ToString", width, digits, input, BenchmarkTiming.Measure(value.ToString));
            }
        }

        private static void Print(string operation, int width, int digits, string input, (double Nanoseconds, double Bytes) result) {
            Console.WriteLine(FormattableString.Invariant(
                $"{operation}\t{width}\t{digits}\t{input}\t{result.Nanoseconds:F1}\t{result.Bytes:F1}"));
        }
    }
}
