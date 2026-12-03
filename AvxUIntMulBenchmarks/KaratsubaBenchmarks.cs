extern alias Sandbox;

using System.Numerics;
using BenchmarkDotNet.Attributes;
using KaratsubaMultiplier = Sandbox::AvxUIntMulSandbox.KaratsubaMultiplier;
using UIntUtil = Sandbox::AvxUInt.UIntUtil;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    public class KaratsubaBenchmarks {
        private readonly KaratsubaMultiplier cutoff16 = new(16), cutoff32 = new(32),
            cutoff64 = new(64), cutoff128 = new(128);
        private uint[] left = null!, right = null!, destination = null!;

        [Params("16x16", "32x32", "64x64", "65x65", "128x128", "256x256",
            "256x192", "256x129", "256x128", "256x64", "1024x1024", "1024x256", "4096x4096", "4096x1024")]
        public string Lengths { get; set; } = null!;

        [GlobalSetup]
        public void SetUp() {
            string[] lengths = Lengths.Split('x');
            int leftLength = int.Parse(lengths[0]), rightLength = int.Parse(lengths[1]);
            Random random = new(Seed);
            left = RandomLimbs(random, leftLength);
            right = RandomLimbs(random, rightLength);
            destination = new uint[leftLength + rightLength];

            BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
            Avx2Schoolbook();
            RequireProduct(expected, nameof(Avx2Schoolbook));
            Karatsuba16();
            RequireProduct(expected, nameof(Karatsuba16));
            Karatsuba32();
            RequireProduct(expected, nameof(Karatsuba32));
            Karatsuba64();
            RequireProduct(expected, nameof(Karatsuba64));
            Karatsuba128();
            RequireProduct(expected, nameof(Karatsuba128));
        }

        [Benchmark(Baseline = true)]
        public uint Avx2Schoolbook() {
            Array.Clear(destination);
            UIntUtil.Fma(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint Karatsuba16() => Run(cutoff16);

        [Benchmark]
        public uint Karatsuba32() => Run(cutoff32);

        [Benchmark]
        public uint Karatsuba64() => Run(cutoff64);

        [Benchmark]
        public uint Karatsuba128() => Run(cutoff128);

        private uint Run(KaratsubaMultiplier multiplier) {
            Array.Clear(destination);
            multiplier.Multiply(destination, left, right);
            return destination[0];
        }

        private void RequireProduct(BigInteger expected, string method) {
            if (ToBigInteger(destination) != expected) {
                throw new InvalidOperationException($"{method}, {Lengths} limbs: product differs from BigInteger.");
            }
        }
    }
}
