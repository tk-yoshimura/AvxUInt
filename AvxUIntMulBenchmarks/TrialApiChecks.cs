extern alias Sandbox;
extern alias Trial;

using System.Numerics;
using Candidate = Trial::AvxUInt;
using static Sandbox::AvxUIntMulSandbox.LimbData;

namespace AvxUIntMulBenchmarks {
    internal static class TrialApiChecks {
        internal static void Verify() {
            uint[] maxHalf = new uint[256], power = new uint[257];
            Array.Fill(maxHalf, uint.MaxValue);
            power[^1] = 1;
            uint[] powerPlus = (uint[])power.Clone();
            powerPlus[0] = 1;
            CheckWidth(maxHalf, powerPlus);
            powerPlus[0] = 2;
            CheckWidth(maxHalf, powerPlus);
            CheckWidth(power, power);

            Parallel.For(0, 24, i => {
                Random random = new(Seed + i);
                uint[] a = RandomLimbs(random, 256 + i), b = RandomLimbs(random, i % 2 == 0 ? 256 : 128);
                Candidate.BigUInt<Candidate.Double<ApiN256>> left = new(a, offset: 0), right = new(b, offset: 0);
                if ((BigInteger)Candidate.BigUInt<Candidate.Double<ApiN256>>.Mul<Candidate.Double<Candidate.Double<ApiN256>>>(
                    left, right) != ToBigInteger(a) * ToBigInteger(b)) {
                    throw new InvalidOperationException($"Parallel public API product {i} differs from BigInteger.");
                }
            });
            Console.WriteLine("Passed 9 public API width checks and 24 parallel multiplications.");
        }

        private static void CheckWidth(uint[] a, uint[] b) {
            Candidate.BigUInt<Candidate.Double<ApiN256>> left = new(a, offset: 0), right = new(b, offset: 0);
            BigInteger expected = ToBigInteger(a) * ToBigInteger(b);
            bool expectedOverflow = expected.GetBitLength() > Candidate.BigUInt<Candidate.Double<ApiN256>>.Bits;
            Verify(() => left * right);
            Verify(() => Candidate.BigUInt<Candidate.Double<ApiN256>>.Mul(left, right));
            Verify(() => Candidate.BigUInt<Candidate.Double<ApiN256>>.Mul<Candidate.Double<ApiN256>>(left, right));

            void Verify(Func<BigInteger> multiply) {
                try {
                    if (multiply() != expected || expectedOverflow) {
                        throw new InvalidOperationException("Unexpected product at the public API width boundary.");
                    }
                }
                catch (OverflowException) when (expectedOverflow) {
                }
            }
        }
    }
}
