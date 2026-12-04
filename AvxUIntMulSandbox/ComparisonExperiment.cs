extern alias R2;
using System.Diagnostics;
using R2UIntUtil = R2::AvxUInt.UIntUtil;

namespace AvxUIntMulSandbox {
    internal static class ComparisonExperiment {
        private delegate uint Compare(uint length, uint[] left, uint[] right);

        private static readonly (string Name, Compare Run)[] operations = [
            ("Compare", (_, a, b) => unchecked((uint)R2UIntUtil.Compare(a, b))),
            ("LessThanOrEqual", (length, a, b) => R2UIntUtil.LessThanOrEqual(length, a, b) ? 1u : 0u),
            ("GreaterThanOrEqual", (length, a, b) => R2UIntUtil.GreaterThanOrEqual(length, a, b) ? 1u : 0u),
            ("MatchBits", R2UIntUtil.MatchBits),
        ];

        internal static void Benchmark() {
            const int samples = 7;
            const double sampleSeconds = 0.002;
            Random random = new(LimbData.Seed);
            Console.WriteLine($"Nanoseconds per call (median of {samples} samples)");
            Console.WriteLine($"Limbs\tDifference\t{string.Join('\t', operations.Select(operation => operation.Name))}");

            foreach (int length in new[] { 4, 8, 9, 16, 31, 32, 33, 65, 128, 256, 1024, 4096 }) {
                (string Name, int Index)[] shapes = [
                    ("top", length - 1), ("next", length - 2), ("middle", length / 2),
                    ("lowest", 0), ("equal", -1), ("mixed", -1),
                ];
                foreach ((string name, int index) in shapes) {
                    (uint[] Left, uint[] Right)[] pairs = new (uint[], uint[])[name == "mixed" ? 128 : 1];
                    for (int i = 0; i < pairs.Length; i++) {
                        uint[] left = LimbData.RandomLimbs(random, length);
                        uint[] right = (uint[])left.Clone();
                        int difference = name == "mixed" ? shapes[i % (shapes.Length - 1)].Index : index;
                        if (difference >= 0) {
                            right[difference] ^= 1u << (i % 32);
                        }
                        pairs[i] = (left, right);
                    }

                    int[] iterations = new int[operations.Length];
                    double[][] times = operations.Select(_ => new double[samples]).ToArray();
                    for (int i = 0; i < operations.Length; i++) {
                        int count = 128;
                        double elapsed;
                        while ((elapsed = Measure(operations[i].Run, pairs, count)) < sampleSeconds / 2) {
                            count *= 2;
                        }
                        iterations[i] = Math.Max(1, (int)(count * sampleSeconds / elapsed));
                    }
                    for (int sample = 0; sample < samples; sample++) {
                        for (int step = 0; step < operations.Length; step++) {
                            int i = (sample + step) % operations.Length;
                            times[i][sample] = Measure(operations[i].Run, pairs, iterations[i]) * 1e9 / iterations[i];
                        }
                    }
                    foreach (double[] series in times) {
                        Array.Sort(series);
                    }
                    IEnumerable<string> medians = times.Select(series => FormattableString.Invariant($"{series[samples / 2]:F1}"));
                    Console.WriteLine($"{length}\t{name}\t{string.Join('\t', medians)}");
                }
            }
        }

        private static double Measure(Compare run, (uint[] Left, uint[] Right)[] pairs, int iterations) {
            uint result = 0;
            uint length = (uint)pairs[0].Left.Length;
            int pairMask = pairs.Length - 1;
            long start = Stopwatch.GetTimestamp();
            for (int i = 0; i < iterations; i++) {
                (uint[] left, uint[] right) = pairs[i & pairMask];
                result += run(length, left, right);
            }
            double elapsed = Stopwatch.GetElapsedTime(start).TotalSeconds;
            GC.KeepAlive(result);
            return elapsed;
        }
    }
}
