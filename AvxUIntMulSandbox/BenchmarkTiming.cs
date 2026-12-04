using System.Diagnostics;

namespace AvxUIntMulSandbox {
    internal static class BenchmarkTiming {
        internal const int Samples = 7;

        internal static (double Nanoseconds, double Bytes) Measure<T>(Func<T> run) {
            const double SampleSeconds = 0.003;
            int iterations = 8;
            double seconds;
            while ((seconds = Sample(run, iterations).Seconds) < SampleSeconds / 2) {
                iterations *= 2;
            }
            iterations = Math.Max(1, (int)(iterations * SampleSeconds / seconds));

            double[] times = new double[Samples];
            long bytes = 0;
            for (int sample = 0; sample < Samples; sample++) {
                (double elapsed, long allocated) = Sample(run, iterations);
                times[sample] = elapsed * 1e9 / iterations;
                bytes += allocated;
            }
            Array.Sort(times);
            return (times[Samples / 2], (double)bytes / (iterations * Samples));
        }

        private static (double Seconds, long Bytes) Sample<T>(Func<T> run, int iterations) {
            T? result = default;
            long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
            long start = Stopwatch.GetTimestamp();
            for (int i = 0; i < iterations; i++) {
                result = run();
            }
            double seconds = Stopwatch.GetElapsedTime(start).TotalSeconds;
            long bytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
            GC.KeepAlive(result);
            return (seconds, bytes);
        }
    }
}
