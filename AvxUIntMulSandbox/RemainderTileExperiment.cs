extern alias R2;

using System.Diagnostics;
using System.Numerics;
using Radix2Avx2 = R2::AvxUIntR2.UIntUtil.Radix2Avx2;
using Radix2Multiplier = R2::AvxUIntR2.UIntUtil.Radix2Multiplier;
using static AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulSandbox {
    internal static class RemainderTileExperiment {
        private delegate void Kernel(Span<uint> destination, ReadOnlySpan<uint> left, ReadOnlySpan<uint> right);

        private static readonly (string Name, Kernel AddProduct)[] Kernels = [
            ("R2 tile", Radix2Avx2.AddProduct),
            ("Round columns", RemainderTileTrial.AddProduct<RemainderTileTrial.RoundedColumns>),
            ("Round output", RemainderTileTrial.AddProduct<RemainderTileTrial.RoundedOutput>),
            ("Fixed lanes", RemainderTileTrial.AddProduct<RemainderTileTrial.FixedLanes>),
            ("Scalar triangle", RemainderTileTrial.AddProduct<RemainderTileTrial.ScalarTriangle>),
            ("Join rows", RemainderTileTrial.AddProduct<RemainderTileTrial.JoinedRows>),
        ];

        private static readonly (int Left, int Right)[] Shapes = [
            (12, 8), (15, 8), (16, 8), (20, 16), (24, 16), (25, 16), (26, 16), (27, 16),
            (28, 8), (28, 12), (28, 13), (28, 14), (28, 15), (28, 16), (28, 17), (28, 24), (28, 28),
            (29, 16), (30, 16), (31, 16), (32, 16), (32, 28), (47, 16), (52, 16),
            (59, 16), (60, 16), (61, 16), (62, 16), (63, 16), (64, 16), (65, 16), (65, 33), (65, 47),
            (99, 16), (123, 16), (123, 31), (123, 47), (124, 16), (127, 16), (128, 16),
            (156, 8), (156, 16), (156, 28), (156, 33), (156, 63), (156, 64), (156, 65),
            (284, 16), (284, 31), (284, 63), (284, 64), (284, 65), (540, 16), (540, 31), (540, 64), (540, 65),
        ];

        internal static void Verify() {
            Random random = new(Seed);
            int checks = 0;
            for (int columns = 1; columns <= 128; columns++) {
                for (int rows = 1; rows <= Math.Min(columns, 33); rows++) {
                    uint[] left = RandomLimbs(random, columns);
                    uint[] right = RandomLimbs(random, rows);
                    checks += Check(left, right, spareLimbs: 0, accumulate: false, random);
                    checks += Check(left, right, spareLimbs: (columns + rows) % 9, accumulate: true, random);
                }
            }

            foreach ((int columns, int rows) in Shapes) {
                uint[] maximumLeft = new uint[columns], maximumRight = new uint[rows];
                Array.Fill(maximumLeft, uint.MaxValue);
                Array.Fill(maximumRight, uint.MaxValue);
                for (int extra = 0; extra <= 8; extra++) {
                    checks += Check(maximumLeft, maximumRight, extra, accumulate: false, random);
                    checks += Check(maximumLeft, maximumRight, extra, accumulate: true, random);
                }
                if (rows > 16) {
                    Array.Clear(maximumRight, 0, 16);
                    checks += Check(maximumLeft, maximumRight, spareLimbs: 0, accumulate: false, random);
                }

                uint[] oneLeft = new uint[columns], oneRight = new uint[rows];
                oneLeft[0] = oneRight[0] = 1;
                uint[] allBitsSet = new uint[columns + rows];
                Array.Fill(allBitsSet, uint.MaxValue);
                checks += CheckResult(oneLeft, oneRight, allBitsSet, BigInteger.One << (32 * allBitsSet.Length));
                uint[] spare = new uint[allBitsSet.Length + 1];
                allBitsSet.CopyTo(spare, 0);
                checks += CheckResult(oneLeft, oneRight, spare, BigInteger.One << (32 * allBitsSet.Length));
            }
            Console.WriteLine($"Verified {checks:N0} remainder-tile cases against BigInteger.");
        }

        private static int Check(uint[] left, uint[] right, int spareLimbs, bool accumulate, Random random) {
            int width = left.Length + right.Length + spareLimbs;
            uint[] initial = accumulate ? RandomLimbs(random, width) : new uint[width];
            // Keep headroom for the product while retaining nonzero limbs in the output.
            if (accumulate) {
                initial[^1] >>= 1;
            }
            BigInteger expected = ToBigInteger(left) * ToBigInteger(right) + ToBigInteger(initial);
            return CheckResult(left, right, initial, expected);
        }

        private static int CheckResult(uint[] left, uint[] right, uint[] initial, BigInteger expected) {
            const uint Guard = 0xC0DEC0DE;
            bool overflow = expected.GetBitLength() > 32L * initial.Length;
            foreach ((string name, Kernel addProduct) in Kernels) {
                uint[] guarded = new uint[initial.Length + 2];
                guarded[0] = guarded[^1] = Guard;
                Span<uint> output = guarded.AsSpan(1, initial.Length);
                initial.CopyTo(output);
                bool threw = false;
                try {
                    addProduct(output, left, right);
                }
                catch (InvalidOperationException) when (overflow) {
                    threw = true;
                }
                if (guarded[0] != Guard || guarded[^1] != Guard || threw != overflow ||
                    (!overflow && ToBigInteger(output.ToArray()) != expected)) {
                    throw new InvalidOperationException($"{name} failed for {left.Length} x {right.Length}, width {initial.Length}.");
                }
            }
            return Kernels.Length;
        }

        internal static void Benchmark(int spareLimbs) {
            const int Samples = 7;
            const double TargetSeconds = 0.004;
            (string Name, Kernel? Run)[] methods = [.. Kernels, ("R2 multiply", null)];
            Console.WriteLine($"Nanoseconds per call (median of {Samples}, {spareLimbs} spare destination limbs)");
            Console.WriteLine($"Left\tRight\t{string.Join('\t', methods.Select(method => method.Name))}");

            foreach ((int columns, int rows) in Shapes) {
                Random random = new(Seed);
                uint[] left = RandomLimbs(random, columns), right = RandomLimbs(random, rows);
                uint[] output = new uint[columns + rows + spareLimbs];
                double[][] times = methods.Select(_ => new double[Samples]).ToArray();
                int iterations = 128;
                foreach ((_, Kernel? run) in methods) {
                    Measure(run, output, left, right, iterations);
                }
                while (true) {
                    double seconds = Measure(methods[0].Run, output, left, right, iterations);
                    if (seconds >= TargetSeconds / 2) {
                        iterations = Math.Max(1, (int)(iterations * (TargetSeconds / seconds)));
                        break;
                    }
                    iterations *= 2;
                }

                // Rotate the measurement order to spread frequency and warm-cache effects.
                for (int sample = 0; sample < Samples; sample++) {
                    for (int step = 0; step < methods.Length; step++) {
                        int i = (sample + step) % methods.Length;
                        times[i][sample] = Measure(methods[i].Run, output, left, right, iterations) * 1e9 / iterations;
                    }
                }
                foreach (double[] series in times) {
                    Array.Sort(series);
                }
                IEnumerable<string> medians = times.Select(series => FormattableString.Invariant($"{series[Samples / 2]:F1}"));
                Console.WriteLine($"{columns}\t{rows}\t{string.Join('\t', medians)}");
            }
        }

        private static double Measure(Kernel? run, uint[] output, uint[] left, uint[] right, int iterations) {
            long start = Stopwatch.GetTimestamp();
            for (int i = 0; i < iterations; i++) {
                output.AsSpan().Clear();
                if (run is null) {
                    Radix2Multiplier.Multiply(output, left, right);
                }
                else {
                    run(output, left, right);
                }
            }
            return Stopwatch.GetElapsedTime(start).TotalSeconds;
        }
    }
}
