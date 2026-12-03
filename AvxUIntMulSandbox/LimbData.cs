using System.Numerics;
using System.Runtime.InteropServices;

namespace AvxUIntMulSandbox {
    internal static class LimbData {
        internal const int Seed = 1234;

        internal static uint[] RandomLimbs(Random random, int length) {
            uint[] value = new uint[length];
            random.NextBytes(MemoryMarshal.AsBytes(value.AsSpan()));
            value[^1] |= 1u;
            return value;
        }

        internal static BigInteger ToBigInteger(uint[] value) {
            return new BigInteger(MemoryMarshal.AsBytes(value.AsSpan()), isUnsigned: true, isBigEndian: false);
        }
    }
}
