extern alias Sandbox;

using System.Numerics;
using BenchmarkDotNet.Attributes;
using BlockedAvx2Multiplier = Sandbox::AvxUIntMulSandbox.BlockedAvx2Multiplier;
using UIntUtil = Sandbox::AvxUInt.UIntUtil;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class BlockedAvx2Benchmarks {
        private readonly BlockedAvx2Multiplier tile16x4 = new(16, 4), tile32x8 = new(32, 8),
            tile64x16 = new(64, 16), tile128x16 = new(128, 16);
        private uint[] left = null!, right = null!, destination = null!;

        [Params("16x16", "31x17", "32x32", "64x64", "256x64", "256x256", "256x256-sparse")]
        public string Shape { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            (left, right) = BenchmarkOperands.Create(Shape);
            destination = new uint[left.Length + right.Length];
            BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
            foreach (Action multiply in new Action[] {
                () => Avx2Schoolbook(), () => Block16x4(), () => Block32x8(), () => Block64x16(), () => Block128x16(),
            }) {
                multiply();
                if (ToBigInteger(destination) != expected) {
                    throw new InvalidOperationException($"Product differs from BigInteger for {Shape}.");
                }
            }
        }

        [Benchmark(Baseline = true)]
        public uint Avx2Schoolbook() {
            Array.Clear(destination);
            UIntUtil.Fma(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint Block16x4() => Run(tile16x4);

        [Benchmark]
        public uint Block32x8() => Run(tile32x8);

        [Benchmark]
        public uint Block64x16() => Run(tile64x16);

        [Benchmark]
        public uint Block128x16() => Run(tile128x16);

        private uint Run(BlockedAvx2Multiplier multiplier) {
            Array.Clear(destination);
            multiplier.Multiply(destination, left, right);
            return destination[0];
        }
    }
}
