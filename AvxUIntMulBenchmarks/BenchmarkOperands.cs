extern alias Sandbox;
global using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    internal static class BenchmarkOperands {
        internal static (uint[] Left, uint[] Right) Create(string shape) {
            string[] parts = shape.Split('x', '-');
            Random random = new(Seed);
            uint[] left = RandomLimbs(random, int.Parse(parts[0]));
            uint[] right = RandomLimbs(random, int.Parse(parts[1]));
            if (parts.Length == 3 && parts[2] == "sparse") {
                MakeSparse(left);
                MakeSparse(right);
            }
            return (left, right);
        }

        private static void MakeSparse(uint[] limbs) {
            for (int i = 1; i < limbs.Length - 1; i++) {
                if (i % 8 != 0) {
                    limbs[i] = 0;
                }
            }
        }
    }
}
