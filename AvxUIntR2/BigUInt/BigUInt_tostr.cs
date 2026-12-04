using System.Diagnostics;

namespace AvxUInt {

    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class BigUInt<N> {

        public override string ToString() {
            int binDigits = (int)Digits;

            if (binDigits == 0) {
                return "0";
            }
            if (binDigits <= 2) {
                return UIntUtil.Pack(value[1], value[0]).ToString();
            }

            const int chunkWidth = 18;
            const UInt64 radix = 1_000_000_000_000_000_000ul;
            const UInt64 reciprocal = 79_228_162_514ul; // floor(2^96 / radix)
            UInt64[] dec = new UInt64[checked(binDigits * 10 / chunkWidth + 1)];
            int decDigits = 0;

            for (int j = binDigits - 1; j >= 0; j--) {
                UInt32 carry = value[j];

                for (int i = 0; i < decDigits; i++) {
                    UInt64 digit = dec[i];
                    // For (digit * 2^32 + carry) / radix, the estimate is at most one too small.
                    // The remainder is below 2 * radix, so subtraction modulo 2^64 recovers it.
                    UInt64 quotient = Math.BigMul(digit, reciprocal, out _);
                    UInt64 remainder = unchecked(((digit << 32) | carry) - quotient * radix);
                    if (remainder >= radix) {
                        quotient++;
                        remainder -= radix;
                    }
                    dec[i] = remainder;
                    carry = (UInt32)quotient;
                }
                if (carry != 0) {
                    dec[decDigits++] = carry;
                }
            }

            int first = decDigits - 1;
            int leadingWidth = 1;
            for (UInt64 leading = dec[first]; leading >= 10ul; leading /= 10ul) {
                leadingWidth++;
            }

            return string.Create(first * chunkWidth + leadingWidth, (dec, first, leadingWidth), static (text, state) => {
                state.dec[state.first].TryFormat(text[..state.leadingWidth], out _);
                int offset = state.leadingWidth;
                for (int i = state.first - 1; i >= 0; i--, offset += chunkWidth) {
                    state.dec[i].TryFormat(text.Slice(offset, chunkWidth), out _, "D18");
                }
            });
        }

        public string ToHexcode() => string.Create(Length * 9 - 1, value, static (text, limbs) => {
            int offset = 0;
            for (int i = limbs.Length - 1; i > 0; i--, offset += 9) {
                limbs[i].TryFormat(text.Slice(offset, 8), out _, "X8");
                text[offset + 8] = ' ';
            }
            limbs[0].TryFormat(text[offset..], out _, "X8");
        });
    }
}
