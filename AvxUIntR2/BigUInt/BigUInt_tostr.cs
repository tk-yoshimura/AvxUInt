using System.Diagnostics;

namespace AvxUInt {

    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class BigUInt<N> {

        public override string ToString() {
            int bin_digits = (int)Digits, dec_digits = 0;

            if (bin_digits == 0) {
                return "0";
            }

            // dec_digits <= bin_digits * digits(2^32 - 1) / digits(10^9 - 1) + 2
            UInt32[] dec = new UInt32[checked(bin_digits * 10 / 9 + 2)];

            for (int j = bin_digits - 1; j >= 0; j--) {

                UInt32 carry = value[j];

                for (int i = 0; i < dec_digits; i++) {
                    UInt64 res = UIntUtil.Pack(dec[i], carry);

                    (carry, dec[i]) = UIntUtil.DecimalUnpack(res);
                }

                if (carry > 0) {
                    (carry, dec[dec_digits]) = UIntUtil.DecimalUnpack(carry);
                    dec_digits++;

                    if (carry > 0) {
                        dec[dec_digits] = carry;
                        dec_digits++;
                    }

#if DEBUG
                    Debug<ArithmeticException>.Assert(carry / UIntUtil.UInt32MaxDecimal == 0);
#endif
                }
            }

            const int chunkWidth = UIntUtil.UInt32MaxDecimalDigits;
            int first = dec_digits - 1;
            int leadingWidth = 1;
            for (UInt32 leading = dec[first]; leading >= 10u; leading /= 10u) {
                leadingWidth++;
            }

            return string.Create(first * chunkWidth + leadingWidth, (dec, first, leadingWidth), static (text, state) => {
                state.dec[state.first].TryFormat(text[..state.leadingWidth], out _);
                int offset = state.leadingWidth;
                for (int i = state.first - 1; i >= 0; i--, offset += chunkWidth) {
                    state.dec[i].TryFormat(text.Slice(offset, chunkWidth), out _, "D9");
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
