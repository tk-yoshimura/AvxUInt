extern alias Sandbox;

using System.Numerics;
using AvxUInt;
using BenchmarkDotNet.Attributes;
using ScalarSchoolbook = Sandbox::AvxUIntMulSandbox.ScalarSchoolbook;
using UIntUtil = Sandbox::AvxUInt.UIntUtil;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    [GenericTypeArguments(typeof(Pow2.N16))]
    [GenericTypeArguments(typeof(Pow2.N64))]
    [GenericTypeArguments(typeof(N65))]
    [GenericTypeArguments(typeof(Pow2.N256))]
    [GenericTypeArguments(typeof(Pow2.N1024))]
    public class MultiplicationBenchmarks<N> where N : struct, IConstant {
        private uint[] left = null!, right = null!, destination = null!;
        private BigUInt<N> expandedLeft = null!, expandedRight = null!;
        private BigUInt<Double<N>> fixedLeft = null!, fixedRight = null!;

        [Params(InputProfile.Dense, InputProfile.Unbalanced, InputProfile.Sparse)]
        public InputProfile Profile { get; set; }

        [GlobalSetup]
        public void SetUp() {
            int length = BigUInt<N>.Length;
            int rightLength = Profile == InputProfile.Unbalanced ? length / 4 : length;
            Random random = new(Seed);
            left = RandomLimbs(random, length);
            right = RandomLimbs(random, rightLength);
            Array.Resize(ref right, length);
            if (Profile == InputProfile.Sparse) {
                for (int i = 1; i < length - 1; i++) {
                    if (i % 8 != 0) {
                        left[i] = 0;
                        right[i] = 0;
                    }
                }
            }

            destination = new uint[BigUInt<Double<N>>.Length];
            expandedLeft = new BigUInt<N>(left, enable_clone: false);
            expandedRight = new BigUInt<N>(right, enable_clone: false);
            fixedLeft = new BigUInt<Double<N>>(left, offset: 0);
            fixedRight = new BigUInt<Double<N>>(right, offset: 0);

            BigInteger expected = ToBigInteger(left) * ToBigInteger(right);
            Avx2Kernel();
            RequireProduct(expected, ToBigInteger(destination), nameof(Avx2Kernel));
            ScalarKernel();
            RequireProduct(expected, ToBigInteger(destination), nameof(ScalarKernel));
            RequireProduct(expected, ExpandedMul(), nameof(ExpandedMul));
            RequireProduct(expected, FixedWidthMul(), nameof(FixedWidthMul));
        }

        [Benchmark(Baseline = true)]
        public uint Avx2Kernel() {
            Array.Clear(destination);
            UIntUtil.Fma(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public uint ScalarKernel() {
            Array.Clear(destination);
            ScalarSchoolbook.Multiply(destination, left, right);
            return destination[0];
        }

        [Benchmark]
        public BigUInt<Double<N>> ExpandedMul() => BigUInt<N>.Mul<Double<N>>(expandedLeft, expandedRight);

        [Benchmark]
        public BigUInt<Double<N>> FixedWidthMul() => BigUInt<Double<N>>.Mul(fixedLeft, fixedRight);

        private void RequireProduct(BigInteger expected, BigInteger actual, string method) {
            if (actual != expected) {
                throw new InvalidOperationException(
                    $"{method}, {BigUInt<N>.Length} limbs, {Profile}: product differs from BigInteger.");
            }
        }
    }

    public enum InputProfile {
        Dense,
        Unbalanced,
        Sparse,
    }

    public struct N65 : IConstant {
        public readonly int Value => 65;
    }
}
