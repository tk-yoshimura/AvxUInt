extern alias Sandbox;
extern alias R2;

using BenchmarkDotNet.Attributes;
using Radix2Avx2 = R2::AvxUIntR2.UIntUtil.Radix2Avx2;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class RemainderSplitBenchmarks {
        private uint[] left = null!, right = null!, destination = null!;

        [Params("31x31", "32x32", "33x33", "63x17", "63x63", "64x64", "65x65", "99x33",
            "127x64", "127x127", "128x128", "129x129")]
        public string Shape { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            (left, right) = BenchmarkOperands.Create(Shape);
            destination = new uint[left.Length + right.Length];
            var expected = ToBigInteger(left) * ToBigInteger(right);
            Current();
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"Power-of-two split differs from BigInteger for {Shape}.");
            }
            MergedColumns();
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"Merged columns differ from BigInteger for {Shape}.");
            }
        }

        [Benchmark(Baseline = true)]
        public uint Current() {
            // Keep the original benchmark name so saved reports retain their baseline.
            Array.Clear(destination);
            Radix2Avx2.AddProductByPowerOfTwoColumns(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint MergedColumns() {
            Array.Clear(destination);
            Radix2Avx2.AddProduct(destination, left, right);
            return destination[0];
        }
    }
}
