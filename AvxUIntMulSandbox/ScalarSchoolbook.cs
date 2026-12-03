namespace AvxUIntMulSandbox {
    internal static class ScalarSchoolbook {
        public static void Multiply(uint[] destination, uint[] left, uint[] right) {
            int leftLength = EffectiveLength(left);
            int rightLength = EffectiveLength(right);
            if (leftLength == 0 || rightLength == 0) {
                return;
            }
            if ((long)leftLength + rightLength - 1 > destination.Length) {
                throw new OverflowException();
            }

            for (int i = 0; i < leftLength; i++) {
                ulong carry = 0;
                for (int j = 0; j < rightLength; j++) {
                    int index = i + j;
                    ulong sum = (ulong)left[i] * right[j] + destination[index] + carry;
                    destination[index] = (uint)sum;
                    carry = sum >> 32;
                }

                if (carry != 0) {
                    int index = i + rightLength;
                    if (index == destination.Length) {
                        throw new OverflowException();
                    }
                    destination[index] = (uint)carry;
                }
            }
        }

        private static int EffectiveLength(uint[] value) {
            int length = value.Length;
            while (length > 0 && value[length - 1] == 0) {
                length--;
            }
            return length;
        }
    }
}
