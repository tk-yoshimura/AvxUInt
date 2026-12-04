using AvxUInt;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Numerics;
using N256 = AvxUInt.Pow2.N256;
using N512 = AvxUInt.Pow2.N512;
using N1024 = AvxUInt.Pow2.N1024;
using AvxUIntR2.UIntUtil;

namespace AvxUIntTest {
    [TestClass]
    public class Radix2Tests {
        [TestMethod]
        public void SmallProductTileAccumulatesAndReportsCarryOutTest() {
            uint[] accum = [uint.MaxValue, 0, 0, 1];
            uint[] left = [3, 7], right = [5, 11];
            BigInteger expected = ReferenceValue(accum) + ReferenceValue(left) * ReferenceValue(right);
            Radix2Avx2.AddProduct(accum, left, right);
            Assert.AreEqual(expected, ReferenceValue(accum));

            Assert.ThrowsExactly<InvalidOperationException>(() => Radix2Avx2.AddProduct([uint.MaxValue, uint.MaxValue], [1u], [1u]));
        }

        [TestMethod]
        public void ProductTilesAccumulateAcrossTheRowJoinBoundariesTest() {
            (int Columns, int Rows)[] shapes = [
                .. Enumerable.Range(16, 17).Select(rows => (28, rows)),
                (32, 24), (32, 32), (156, 47),
            ];

            foreach ((int columns, int rows) in shapes) {
                uint[] left = CreateLimbs(columns, uint.MaxValue);
                uint[] right = CreateLimbs(rows, uint.MaxValue);
                uint[] initial = CreateLimbs(columns + rows, uint.MaxValue);
                initial[^1] = 0u;
                left[^1] >>= 1;

                AssertTileAccumulates(left, right, initial);
            }
        }

        [TestMethod]
        public void ProductTilesHandleAZeroBlockOnEitherSideOfARowJoinTest() {
            const int columns = 156, rows = 47;
            uint[] left = CreateLimbs(columns, 0xFEDCBA98u);
            uint[] initial = CreateLimbs(columns + rows, 0x89ABCDEFu);
            initial[^1] = 0u;

            foreach ((int start, int count) in new[] { (16, 16), (32, 15) }) {
                uint[] right = CreateLimbs(rows, 0x80000001u);
                Array.Clear(right, start, count);
                AssertTileAccumulates(left, right, initial);
            }
        }

        [TestMethod]
        public void JoinedProductTilesPropagateCarryPastTheLastLimbTest() {
            const int columns = 28;
            uint[] left = CreateLimbs(columns, uint.MaxValue);
            foreach (int rows in new[] { 17, 28 }) {
                uint[] right = CreateLimbs(rows, uint.MaxValue);
                int width = columns + rows;
                uint[] withSpareLimbs = CreateLimbs(width + 2, uint.MaxValue);
                withSpareLimbs[^1] = 0u;
                AssertTileAccumulates(left, right, withSpareLimbs);

                uint[] exactWidth = CreateLimbs(width, uint.MaxValue);
                Assert.ThrowsExactly<InvalidOperationException>(() => Radix2Avx2.AddProduct(exactWidth, left, right),
                    $"{columns} × {rows} limbs");
            }
        }

        [TestMethod]
        public void KaratsubaLimbArithmeticPropagatesCarryAndBorrowBeyondTheSourceTest() {
            uint[] limbs = [uint.MaxValue, uint.MaxValue, 0, 7];
            BigInteger initial = ReferenceValue(limbs);
            LimbArithmetic.Add(limbs, [1u]);
            Assert.AreEqual(initial + 1, ReferenceValue(limbs));
            LimbArithmetic.Subtract(limbs, [1u]);
            Assert.AreEqual(initial, ReferenceValue(limbs));

            Assert.ThrowsExactly<InvalidOperationException>(() => LimbArithmetic.Add([uint.MaxValue], [1u]));
            Assert.ThrowsExactly<InvalidOperationException>(() => LimbArithmetic.Subtract([0u], [1u]));
        }

        [TestMethod]
        public void FusedProductsHandleSparseTailFactorsOnEitherSideTest() {
            uint[] denseLimbs = CreateLimbs(19, 0x88776655u);
            uint[] sparseLimbs = CreateLimbs(19, 0xFEDCBA98u);
            foreach (int index in new[] { 1, 5, 12, 16, 17 }) {
                sparseLimbs[index] = 0;
            }
            BigUInt<N256> dense = new(denseLimbs, offset: 0), sparse = new(sparseLimbs, offset: 0);
            BigInteger product = ReferenceValue(denseLimbs) * ReferenceValue(sparseLimbs);
            BigUInt<N256> small = new(7u), full = BigUInt<N256>.Full;

            Assert.AreEqual(product, (BigInteger)(dense * sparse));
            Assert.AreEqual(product, (BigInteger)(sparse * dense));
            Assert.AreEqual(product + 7, (BigInteger)BigUInt<N256>.Fma(small, dense, sparse));
            Assert.AreEqual(product + 7, (BigInteger)BigUInt<N256>.Fma(small, sparse, dense));
            Assert.AreEqual((BigInteger)full - product, (BigInteger)BigUInt<N256>.Fms(full, dense, sparse));
            Assert.AreEqual((BigInteger)full - product, (BigInteger)BigUInt<N256>.Fms(full, sparse, dense));
        }

        [TestMethod]
        public void DenseFusedProductsRejectAResultSeveralLimbsTooNarrowTest() {
            BigUInt<N256> left = new(CreateLimbs(80, uint.MaxValue), offset: 0);
            BigUInt<N256> right = new(CreateLimbs(81, 0x80000001u), offset: 0);
            BigUInt<Pow2.N128> empty = BigUInt<Pow2.N128>.Zero, full = BigUInt<Pow2.N128>.Full;

            Assert.ThrowsExactly<OverflowException>(() => BigUInt<N256>.Fma<Pow2.N128>(empty, left, right));
            Assert.ThrowsExactly<OverflowException>(() => BigUInt<N256>.Fms<Pow2.N128>(full, left, right));
            Assert.IsTrue(empty.IsZero);
            Assert.IsTrue(full.IsFull);
        }

        [TestMethod]
        public void MultiplyAcrossRecursionAndTileBoundariesTest() {
            (int Left, int Right)[] shapes = [
                (31, 8), (129, 16), (128, 127), (128, 128), (129, 129),
                (256, 128), (257, 128), (383, 191), (511, 255),
            ];

            foreach ((int left, int right) in shapes) {
                AssertExpandedProduct(CreateLimbs(left, uint.MaxValue), CreateLimbs(right, 0x80000001u));
            }
        }

        [TestMethod]
        public void MultiplyWithEachKaratsubaDifferenceSignTest() {
            uint[] positiveDifference = CreateHalves(3u, 5u);
            uint[] negativeDifference = CreateHalves(5u, 3u);
            uint[] zeroDifference = CreateHalves(7u, 7u);

            AssertExpandedProduct(positiveDifference, positiveDifference);
            AssertExpandedProduct(positiveDifference, negativeDifference);
            AssertExpandedProduct(positiveDifference, zeroDifference);
        }

        [TestMethod]
        public void MultiplyWithEmptyChildAndSparseTileRowTest() {
            uint[] left = CreateLimbs(512, uint.MaxValue), right = CreateLimbs(512, 0xF0000001u);
            Array.Clear(left, 0, 128);
            Array.Clear(right, 192, 16);

            AssertExpandedProduct(left, right);
        }

        [TestMethod]
        public void MultiplyFixedWidthChecksUpperLimbTest() {
            uint[] a = CreateLimbs(128, uint.MaxValue), b = CreateLimbs(129, uint.MaxValue);
            a[^1] = b[^1] = 1u;
            BigUInt<N256> left = new(a, offset: 0), fits = new(b, offset: 0);
            BigInteger expected = ReferenceValue(a) * ReferenceValue(b);

            Assert.AreEqual(expected, (BigInteger)(left * fits));
            Assert.AreEqual(expected, (BigInteger)BigUInt<N256>.Mul(fits, left));

            BigUInt<N256> fullLeft = new(CreateLimbs(128, uint.MaxValue), offset: 0);
            BigUInt<N256> fullRight = new(CreateLimbs(129, uint.MaxValue), offset: 0);
            BigUInt<N256> tooWide = new(CreateLimbs(130, uint.MaxValue), offset: 0);

            Assert.ThrowsExactly<OverflowException>(() => { _ = fullLeft * fullRight; });
            Assert.ThrowsExactly<OverflowException>(() => { _ = fullLeft * tooWide; });
        }

        private static void AssertExpandedProduct(uint[] left, uint[] right) {
            BigUInt<N512> a = new(left, offset: 0), b = new(right, offset: 0);
            BigInteger expected = ReferenceValue(left) * ReferenceValue(right);

            Assert.AreEqual(expected, (BigInteger)BigUInt<N512>.Mul<N1024>(a, b), $"{left.Length} × {right.Length} limbs");
            Assert.AreEqual(expected, (BigInteger)BigUInt<N512>.Mul<N1024>(b, a), $"{right.Length} × {left.Length} limbs");
            Assert.AreEqual(ReferenceValue(left), (BigInteger)a);
            Assert.AreEqual(ReferenceValue(right), (BigInteger)b);
        }

        private static void AssertTileAccumulates(uint[] left, uint[] right, uint[] initial) {
            const uint Guard = 0xA1B2C3D4u;
            string shape = $"{left.Length} × {right.Length} limbs into {initial.Length} limbs";
            uint[] guarded = new uint[initial.Length + 2];
            guarded[0] = guarded[^1] = Guard;
            Span<uint> destination = guarded.AsSpan(1, initial.Length);
            initial.AsSpan().CopyTo(destination);
            BigInteger expected = ReferenceValue(initial) + ReferenceValue(left) * ReferenceValue(right);

            Radix2Avx2.AddProduct(destination, left, right);

            Assert.AreEqual(expected, ReferenceValue(destination), shape);
            Assert.AreEqual(Guard, guarded[0], shape);
            Assert.AreEqual(Guard, guarded[^1], shape);
        }

        private static uint[] CreateLimbs(int length, uint value) {
            uint[] limbs = new uint[length];
            Array.Fill(limbs, value);
            return limbs;
        }

        private static uint[] CreateHalves(uint low, uint high) {
            uint[] limbs = new uint[256];
            limbs.AsSpan(0, 128).Fill(low);
            limbs.AsSpan(128).Fill(high);
            return limbs;
        }

        private static BigInteger ReferenceValue(ReadOnlySpan<uint> limbs) {
            BigInteger value = BigInteger.Zero;
            for (int i = limbs.Length - 1; i >= 0; i--) {
                value = (value << 32) | limbs[i];
            }
            return value;
        }
    }
}
