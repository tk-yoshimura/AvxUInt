extern alias Sandbox;
extern alias R2;

using System.Numerics;
using BenchmarkDotNet.Attributes;
using KaratsubaMultiplier = Sandbox::AvxUIntMulSandbox.KaratsubaMultiplier;
using Radix2Multiplier = R2::AvxUIntR2.UIntUtil.Radix2Multiplier;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class Radix2RecursionBenchmarks {
        private readonly KaratsubaMultiplier trial = new(128, new(128, 16), usePooledScratch: true);
        private uint[] left = null!, right = null!, destination = null!;

        [Params("64x64", "127x127", "128x128", "129x129", "256x256", "257x257", "1024x1024", "1025x257")]
        public string Shape { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            (left, right) = BenchmarkOperands.Create(Shape);
            destination = new uint[left.Length + right.Length];
            BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
            Trial();
            RequireProduct(expected);
            foreach (int threshold in new[] { 64, 128, 256 }) {
                Run(threshold);
                RequireProduct(expected);
            }
        }

        [Benchmark(Baseline = true)]
        public uint Trial() {
            Array.Clear(destination);
            trial.Multiply(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint Threshold64() => Run(64);

        [Benchmark]
        public uint Threshold128() => Run(128);

        [Benchmark]
        public uint Threshold256() => Run(256);

        private uint Run(int threshold) {
            Array.Clear(destination);
            Radix2Multiplier.Multiply(destination, left, right, threshold);
            return destination[0];
        }

        private void RequireProduct(BigInteger expected) {
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"Recursion product differs from BigInteger for {Shape}.");
            }
        }
    }
}
