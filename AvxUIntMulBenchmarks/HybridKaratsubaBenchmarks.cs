extern alias Sandbox;

using System.Numerics;
using BenchmarkDotNet.Attributes;
using BlockedAvx2Multiplier = Sandbox::AvxUIntMulSandbox.BlockedAvx2Multiplier;
using KaratsubaMultiplier = Sandbox::AvxUIntMulSandbox.KaratsubaMultiplier;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class HybridKaratsubaBenchmarks {
        private static readonly BlockedAvx2Multiplier leaf = new(128, 16);
        private readonly KaratsubaMultiplier original = new(64), cutoff64 = new(64, leaf),
            cutoff128 = new(128, leaf), cutoff256 = new(256, leaf),
            narrowBlock = new(128, leaf, 75), wideBlock = new(128, leaf, 125);
        private uint[] left = null!, right = null!, destination = null!;

        [Params("64x64", "128x128", "256x256", "1024x128", "1024x256", "2048x512", "4096x4096")]
        public string Shape { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            (left, right) = BenchmarkOperands.Create(Shape);
            destination = new uint[left.Length + right.Length];
            BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
            foreach (KaratsubaMultiplier multiplier in new[] { original, cutoff64, cutoff128, cutoff256, narrowBlock, wideBlock }) {
                Run(multiplier);
                RequireProduct(expected);
            }
            BlockedOnly();
            RequireProduct(expected);
        }

        [Benchmark(Baseline = true)]
        public uint OriginalKaratsuba64() => Run(original);

        [Benchmark]
        public uint BlockedOnly() {
            Array.Clear(destination);
            leaf.Multiply(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint BlockedKaratsuba64() => Run(cutoff64);

        [Benchmark]
        public uint BlockedKaratsuba128() => Run(cutoff128);

        [Benchmark]
        public uint BlockedKaratsuba256() => Run(cutoff256);

        [Benchmark]
        public uint BlockWidth75Percent() => Run(narrowBlock);

        [Benchmark]
        public uint BlockWidth125Percent() => Run(wideBlock);

        private uint Run(KaratsubaMultiplier multiplier) {
            Array.Clear(destination);
            multiplier.Multiply(destination, left, right);
            return destination[0];
        }

        private void RequireProduct(BigInteger expected) {
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"Product differs from BigInteger for {Shape}.");
            }
        }
    }
}
