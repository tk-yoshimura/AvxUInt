extern alias R2;
using System.Runtime.CompilerServices;
using Radix2Multiplier = R2::AvxUIntR2.UIntUtil.Radix2Multiplier;

namespace AvxUIntMulSandbox {
    internal readonly struct ShortOperandBlock : Radix2Multiplier.IUnbalancedBlock {
        public static int Select(int shorter) => shorter;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Multiply(uint[] destination, uint[] left, uint[] right) =>
            Radix2Multiplier.Multiply<ShortOperandBlock>(destination, left, right, Radix2Multiplier.recursion_threshold);
    }
}
