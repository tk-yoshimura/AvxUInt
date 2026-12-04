using AvxUInt;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AvxUIntTest {
    [TestClass]
    public class DecimalTests {
        [TestMethod]
        public void DecimalRepeatedLookupsReturnTheRequestedPowerTest() {
            BigUInt<N4> ten = BigUInt<N4>.Decimal(1), thousand = BigUInt<N4>.Decimal(3);
            Assert.AreEqual(new BigUInt<N4>(10u), ten);
            Assert.AreEqual(new BigUInt<N4>(1000u), thousand);
            Assert.AreEqual(ten, BigUInt<N4>.Decimal(1));
            Assert.AreEqual(thousand, BigUInt<N4>.Decimal(3));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BigUInt<N4>.Decimal(-1));
        }

        [TestMethod]
        public void DecimalTest() {
            for (int i = 0; i <= BigUInt<N4>.MaxDecimalDigits; i++) {
                Assert.AreEqual("1" + new string('0', i), BigUInt<N4>.Decimal(i).ToString());
            }
            for (int i = 0; i <= BigUInt<N8>.MaxDecimalDigits; i++) {
                Assert.AreEqual("1" + new string('0', i), BigUInt<N8>.Decimal(i).ToString());
            }
        }
    }
}
