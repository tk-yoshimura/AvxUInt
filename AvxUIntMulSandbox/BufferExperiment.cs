extern alias R2;

using System.Numerics;
using R2UIntUtil = R2::AvxUInt.UIntUtil;

namespace AvxUIntMulSandbox {
    internal static class BufferExperiment {
        internal static void Benchmark() {
            Console.WriteLine($"Median of {BenchmarkTiming.Samples} samples per operation");
            Console.WriteLine("Operation\tWidth\tShape\tNanoseconds");

            foreach (int width in new[] { 4, 8, 9, 16, 17, 32, 33, 65, 128, 256, 1024, 8192 }) {
                uint[] source = LimbData.RandomLimbs(new Random(LimbData.Seed), width);
                BenchmarkShift(source, blocks: 0);
                if (width > 9) {
                    BenchmarkShift(source, width / 2);
                }
                BenchmarkClear(width);
                BenchmarkDigits(width);
            }
        }

        private static void BenchmarkShift(uint[] source, int blocks) {
            const int Bits = 13;
            BigInteger original = LimbData.ToBigInteger(source);
            int shift = blocks * 32 + Bits;
            BigInteger mask = (BigInteger.One << (source.Length * 32)) - 1;
            VerifyAndMeasure("LeftShiftCopy", (original << shift) & mask, shiftLeft: true);
            VerifyAndMeasure("RightShiftCopy", original >> shift, shiftLeft: false);

            void VerifyAndMeasure(string name, BigInteger expected, bool shiftLeft) {
                uint[] result = R2UIntUtil.CopyBitShift(source, blocks, Bits, shiftLeft);
                if (LimbData.ToBigInteger(result) != expected || LimbData.ToBigInteger(source) != original) {
                    throw new InvalidOperationException($"Incorrect {name} for {source.Length} limbs and shift {shift}.");
                }
                Print(name, source.Length, $"{blocks}-blocks", () => R2UIntUtil.CopyBitShift(source, blocks, Bits, shiftLeft));
            }
        }

        private static void BenchmarkClear(int width) {
            uint[] buffer = new uint[width];
            Array.Fill(buffer, uint.MaxValue);
            R2UIntUtil.Zeroset(buffer);
            if (buffer.AsSpan().ContainsAnyExcept(0u)) {
                throw new InvalidOperationException($"Incorrect full clear for {width} limbs.");
            }

            Print("Zeroset", width, "all", () => {
                R2UIntUtil.Zeroset(buffer);
                return buffer;
            });

            foreach (int count in new[] { 1, 3, width - 2 }.Distinct()) {
                Array.Fill(buffer, uint.MaxValue);
                R2UIntUtil.Zeroset(buffer, 1, (uint)count);
                if (buffer[0] != uint.MaxValue || buffer.AsSpan(1, count).ContainsAnyExcept(0u) ||
                    buffer.AsSpan(1 + count).ContainsAnyExcept(uint.MaxValue)) {
                    throw new InvalidOperationException($"Incorrect clear for a range of {count} in {width} limbs.");
                }
                Print("Zeroset", width, $"{count}-limbs", () => {
                    R2UIntUtil.Zeroset(buffer, 1, (uint)count);
                    return buffer;
                });
            }
        }

        private static void BenchmarkDigits(int width) {
            (string Shape, int LeadingZeros)[] shapes = [
                ("top", 0), ("next", 1), ("high-vector", Math.Min(7, width - 1)), ("group", Math.Min(29, width - 1)),
                ("lowest", width - 1), ("zero", width),
            ];
            foreach ((string shape, int zeros) in shapes.DistinctBy(item => item.LeadingZeros)) {
                uint[] buffer = new uint[width];
                int digits = width - zeros;
                if (digits != 0) {
                    buffer[digits - 1] = 1u;
                }
                if (R2UIntUtil.Digits(buffer) != digits) {
                    throw new InvalidOperationException($"Incorrect significant length for {width} limbs with {zeros} leading zeros.");
                }
                Print("Digits", width, shape, () => R2UIntUtil.Digits(buffer));
            }
        }

        private static void Print<T>(string operation, int width, string shape, Func<T> run) {
            (double ns, _) = BenchmarkTiming.Measure(run);
            Console.WriteLine(FormattableString.Invariant($"{operation}\t{width}\t{shape}\t{ns:F1}"));
        }
    }
}
