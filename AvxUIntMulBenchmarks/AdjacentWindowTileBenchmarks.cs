extern alias Sandbox;
extern alias R2;

using BenchmarkDotNet.Attributes;
using AdjacentWindowTile = Sandbox::AvxUIntMulSandbox.AdjacentWindowTile;
using Radix2Avx2 = R2::AvxUIntR2.UIntUtil.Radix2Avx2;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class AdjacentWindowTileBenchmarks {
        private uint[] padded = null!, right = null!, destination = null!;
        private int columns;

        [Params("8x8", "16x8", "16x16", "32x8", "32x16", "64x8", "64x16", "128x8", "128x16")]
        public string Shape { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            (uint[] left, right) = BenchmarkOperands.Create(Shape);
            columns = left.Length;
            padded = AdjacentWindowTile.PadColumns(left);
            destination = new uint[columns + right.Length];
            var expected = ToBigInteger(left) * ToBigInteger(right);
            Current();
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"R2 tile differs from BigInteger for {Shape}.");
            }
            ReuseAdjacentWindow();
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"Adjacent-window tile differs from BigInteger for {Shape}.");
            }
        }

        [Benchmark(Baseline = true)]
        public uint Current() {
            Array.Clear(destination);
            Radix2Avx2.AddPowerOfTwoTile(destination, padded, columns, right);
            return destination[0];
        }

        [Benchmark]
        public uint ReuseAdjacentWindow() {
            Array.Clear(destination);
            AdjacentWindowTile.AddProduct(destination, padded, columns, right);
            return destination[0];
        }
    }
}
