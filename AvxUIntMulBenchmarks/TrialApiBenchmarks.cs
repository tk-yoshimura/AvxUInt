extern alias Sandbox;
extern alias Trial;
extern alias R2;

using System.Numerics;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Baseline = AvxUInt;
using Candidate = Trial::AvxUInt;
using Radix2 = R2::AvxUInt;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    [MemoryDiagnoser]
    [MedianColumn]
    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory, BenchmarkLogicalGroupRule.ByParams)]
    [GenericTypeArguments(typeof(ApiN8))]
    [GenericTypeArguments(typeof(ApiN64))]
    [GenericTypeArguments(typeof(ApiN65))]
    [GenericTypeArguments(typeof(ApiN256))]
    [GenericTypeArguments(typeof(ApiN257))]
    [GenericTypeArguments(typeof(ApiN1024))]
    public class TrialApiBenchmarks<N> where N : struct, Baseline.IConstant, Candidate.IConstant, Radix2.IConstant {
        private Baseline.BigUInt<N> left = null!, right = null!;
        private Candidate.BigUInt<N> trialLeft = null!, trialRight = null!;
        private Radix2.BigUInt<N> r2Left = null!, r2Right = null!;
        private Baseline.BigUInt<Baseline.Double<N>> fixedLeft = null!, fixedRight = null!;
        private Candidate.BigUInt<Candidate.Double<N>> trialFixedLeft = null!, trialFixedRight = null!;
        private Radix2.BigUInt<Radix2.Double<N>> r2FixedLeft = null!, r2FixedRight = null!;

        [Params(InputProfile.Dense, InputProfile.Unbalanced, InputProfile.Sparse)]
        public InputProfile Profile { get; set; }

        [GlobalSetup]
        public void SetUp() {
            int length = Baseline.BigUInt<N>.Length;
            int rightLength = Profile == InputProfile.Unbalanced ? length / 4 : length;
            string shape = $"{length}x{rightLength}" + (Profile == InputProfile.Sparse ? "-sparse" : "");
            (uint[] a, uint[] b) = BenchmarkOperands.Create(shape);
            Array.Resize(ref b, length);
            left = new(a, enable_clone: false);
            right = new(b, enable_clone: false);
            trialLeft = new(a, enable_clone: false);
            trialRight = new(b, enable_clone: false);
            r2Left = new(a, enable_clone: false);
            r2Right = new(b, enable_clone: false);
            fixedLeft = new(a, offset: 0);
            fixedRight = new(b, offset: 0);
            trialFixedLeft = new(a, offset: 0);
            trialFixedRight = new(b, offset: 0);
            r2FixedLeft = new(a, offset: 0);
            r2FixedRight = new(b, offset: 0);

            BigInteger expected = ToBigInteger(a) * ToBigInteger(b);
            if ((BigInteger)(Baseline.BigUInt<Baseline.Double<N>>)BaselineExpanded() != expected ||
                (BigInteger)(Candidate.BigUInt<Candidate.Double<N>>)TrialExpanded() != expected ||
                (BigInteger)(Baseline.BigUInt<Baseline.Double<N>>)BaselineFixedWidth() != expected ||
                (BigInteger)(Candidate.BigUInt<Candidate.Double<N>>)TrialFixedWidth() != expected ||
                (BigInteger)(Radix2.BigUInt<Radix2.Double<N>>)R2Expanded() != expected ||
                (BigInteger)(Radix2.BigUInt<Radix2.Double<N>>)R2FixedWidth() != expected) {
                throw new InvalidOperationException($"API product differs from BigInteger for {shape}.");
            }
        }

        [Benchmark(Baseline = true), BenchmarkCategory("Expanded")]
        public object BaselineExpanded() =>
            Baseline.BigUInt<N>.Mul<Baseline.Double<N>>(left, right);

        [Benchmark, BenchmarkCategory("Expanded")]
        public object TrialExpanded() =>
            Candidate.BigUInt<N>.Mul<Candidate.Double<N>>(trialLeft, trialRight);

        [Benchmark, BenchmarkCategory("Expanded")]
        public object R2Expanded() => Radix2.BigUInt<N>.Mul<Radix2.Double<N>>(r2Left, r2Right);

        [Benchmark(Baseline = true), BenchmarkCategory("FixedWidth")]
        public object BaselineFixedWidth() =>
            Baseline.BigUInt<Baseline.Double<N>>.Mul(fixedLeft, fixedRight);

        [Benchmark, BenchmarkCategory("FixedWidth")]
        public object TrialFixedWidth() =>
            Candidate.BigUInt<Candidate.Double<N>>.Mul(trialFixedLeft, trialFixedRight);

        [Benchmark, BenchmarkCategory("FixedWidth")]
        public object R2FixedWidth() => Radix2.BigUInt<Radix2.Double<N>>.Mul(r2FixedLeft, r2FixedRight);
    }

    public struct ApiN8 : Baseline.IConstant, Candidate.IConstant, Radix2.IConstant {
        public readonly int Value => 8;
    }
    public struct ApiN64 : Baseline.IConstant, Candidate.IConstant, Radix2.IConstant {
        public readonly int Value => 64;
    }
    public struct ApiN65 : Baseline.IConstant, Candidate.IConstant, Radix2.IConstant {
        public readonly int Value => 65;
    }
    public struct ApiN256 : Baseline.IConstant, Candidate.IConstant, Radix2.IConstant {
        public readonly int Value => 256;
    }
    public struct ApiN257 : Baseline.IConstant, Candidate.IConstant, Radix2.IConstant {
        public readonly int Value => 257;
    }
    public struct ApiN1024 : Baseline.IConstant, Candidate.IConstant, Radix2.IConstant {
        public readonly int Value => 1024;
    }
}
