extern alias Sandbox;
extern alias R2;

using System.Numerics;
using BenchmarkDotNet.Attributes;
using Radix2Multiplier = R2::AvxUIntR2.UIntUtil.Radix2Multiplier;
using ShortOperandBlock = Sandbox::AvxUIntMulSandbox.ShortOperandBlock;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class UnbalancedBlockBenchmarks {
        private uint[] left = null!, right = null!, destination = null!;

        [Params("511x255", "512x255", "768x255", "1024x255", "1024x256", "1024x257", "1025x257",
            "2048x511", "2048x512", "2048x513", "1024x1024")]
        public string Shape { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            (left, right) = BenchmarkOperands.Create(Shape);
            destination = new uint[left.Length + right.Length];
            BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
            PowerOfTwo();
            RequireProduct(expected, nameof(PowerOfTwo));
            ShortOperand();
            RequireProduct(expected, nameof(ShortOperand));
        }

        [Benchmark(Baseline = true)]
        public uint PowerOfTwo() {
            Array.Clear(destination);
            Radix2Multiplier.Multiply(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint ShortOperand() {
            Array.Clear(destination);
            ShortOperandBlock.Multiply(destination, left, right);
            return destination[0];
        }

        private void RequireProduct(BigInteger expected, string method) {
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"{method} product differs from BigInteger for {Shape}.");
            }
        }
    }
}
