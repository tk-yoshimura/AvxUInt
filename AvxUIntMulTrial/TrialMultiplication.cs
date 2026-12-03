using System.Runtime.CompilerServices;
using AvxUIntMulSandbox;

namespace AvxUInt {
    internal static class TrialMultiplication {
        private static readonly KaratsubaMultiplier multiplier = new(128, new(128, 16), usePooledScratch: true);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Multiply(uint[] destination, uint[] left, uint[] right) {
            if (left.Length <= 16 || right.Length <= 16) {
                UIntUtil.Fma(destination, left, right);
            }
            else {
                multiplier.Multiply(destination, left, right);
            }
        }
    }
}
