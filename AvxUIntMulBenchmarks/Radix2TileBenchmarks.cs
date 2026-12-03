extern alias Sandbox;
extern alias R2;

using System.Numerics;
using BenchmarkDotNet.Attributes;
using ExistingTile = Sandbox::AvxUIntMulSandbox.BlockedAvx2Multiplier;
using Radix2Avx2 = R2::AvxUIntR2.UIntUtil.Radix2Avx2;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class Radix2TileBenchmarks {
        private readonly ExistingTile existingTile = new(128, 16);
        private uint[] left = null!, right = null!, destination = null!;

        [Params("8x8", "16x16", "31x31", "32x32", "33x33", "63x63", "64x64", "65x65",
            "127x127", "128x128", "129x129", "129x17", "256x16")]
        public string Shape { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            (left, right) = BenchmarkOperands.Create(Shape);
            destination = new uint[left.Length + right.Length];
            BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
            Existing();
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"Existing tile differs from BigInteger for {Shape}.");
            }
            Radix2();
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"R2 tile differs from BigInteger for {Shape}.");
            }
        }

        [Benchmark(Baseline = true)]
        public uint Existing() {
            Array.Clear(destination);
            existingTile.AddProduct(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint Radix2() {
            Array.Clear(destination);
            Radix2Avx2.AddProduct(destination, left, right);
            return destination[0];
        }
    }
}
