#if DEBUG
using AvxUInt;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Runtime.Intrinsics;

namespace AvxUIntTest {
    [TestClass]
    public class DebugSimdBoundsTests {
        private static readonly int lanes = Vector256<uint>.Count;
        private const uint StoreValue = 0xFEDCBA98u;

        [TestMethod]
        public unsafe void VectorLoadsCheckBothEndsOfTheLogicalBufferTest() {
            VerifyLogicalBounds(lanes, static (ptr, start, length) => {
                Vector256<uint> data = UIntUtil.Load(ptr, start, length);
                Assert.AreEqual(ptr[0], data.GetElement(0));
                Assert.AreEqual(ptr[lanes - 1], data.GetElement(lanes - 1));
            });
            VerifyLogicalBounds(2 * lanes, static (ptr, start, length) => {
                var (first, last) = UIntUtil.LoadX2(ptr, start, length);
                Assert.AreEqual(ptr[0], first.GetElement(0));
                Assert.AreEqual(ptr[2 * lanes - 1], last.GetElement(lanes - 1));
            });
            VerifyLogicalBounds(4 * lanes, static (ptr, start, length) => {
                var (first, _, _, last) = UIntUtil.LoadX4(ptr, start, length);
                Assert.AreEqual(ptr[0], first.GetElement(0));
                Assert.AreEqual(ptr[4 * lanes - 1], last.GetElement(lanes - 1));
            });
        }

        [TestMethod]
        public unsafe void VectorStoresCheckBothEndsOfTheLogicalBufferTest() {
            Vector256<uint> data = Vector256.Create(StoreValue);
            VerifyStoredLanes(VerifyLogicalBounds(lanes, (ptr, start, length) => UIntUtil.Store(ptr, data, start, length)));
            VerifyStoredLanes(VerifyLogicalBounds(2 * lanes, (ptr, start, length) => UIntUtil.StoreX2(ptr, data, data, start, length)));
            VerifyStoredLanes(VerifyLogicalBounds(4 * lanes, (ptr, start, length) => UIntUtil.StoreX4(ptr, data, data, data, data, start, length)));

            static void VerifyStoredLanes(uint[] backing) {
                Assert.AreEqual(1u, backing[0]);
                Assert.AreEqual(2u, backing[1]);
                foreach (uint lane in backing.AsSpan(2, backing.Length - 3)) {
                    Assert.AreEqual(StoreValue, lane);
                }
                Assert.AreEqual((uint)backing.Length, backing[^1]);
            }
        }

        [TestMethod]
        public unsafe void MaskedAccessChecksTheHighestEnabledLaneAndAcceptsAnEmptyMaskAtTheEndTest() {
            Vector256<uint> sparse = Vector256<uint>.Zero.WithElement(1, uint.MaxValue).WithElement(lanes - 1, uint.MaxValue);
            Vector256<uint> data = Vector256.Create(StoreValue);

            VerifyLogicalBounds(lanes, (ptr, start, length) => {
                Vector256<uint> loaded = UIntUtil.MaskLoad(ptr, sparse, start, length);
                Assert.AreEqual(0u, loaded.GetElement(0));
                Assert.AreEqual(ptr[1], loaded.GetElement(1));
                Assert.AreEqual(ptr[lanes - 1], loaded.GetElement(lanes - 1));
            });
            uint[] stored = VerifyLogicalBounds(lanes, (ptr, start, length) => UIntUtil.MaskStore(ptr, data, sparse, start, length));
            for (int i = 0; i < stored.Length; i++) {
                uint expected = i == 3 || i == lanes + 1 ? StoreValue : (uint)(i + 1);
                Assert.AreEqual(expected, stored[i]);
            }

            fixed (uint* buffer = stored) {
                int length = stored.Length - 1;
                uint* end = buffer + length;
                uint last = stored[^1];
                Assert.AreEqual(Vector256<uint>.Zero, UIntUtil.MaskLoad(end, Vector256<uint>.Zero, buffer, length));
                UIntUtil.MaskStore(end, data, Vector256<uint>.Zero, buffer, length);
                Assert.AreEqual(last, stored[^1]);
            }
        }

        private unsafe delegate void SimdAccess(uint* pointer, uint* start, int length);

        private static unsafe uint[] VerifyLogicalBounds(int width, SimdAccess access) {
            int length = width + 1;
            // Reserve a real element on both sides so a failed guard cannot access unallocated memory.
            uint[] storage = Enumerable.Range(1, length + 2).Select(i => (uint)i).ToArray();
            fixed (uint* backing = storage) {
                nint start = (nint)(backing + 1);
                access((uint*)start + 1, (uint*)start, length);
                uint[] afterValidAccess = (uint[])storage.Clone();
                Assert.ThrowsExactly<AccessViolationException>(() => access((uint*)start - 1, (uint*)start, length));
                Assert.ThrowsExactly<AccessViolationException>(() => access((uint*)start + 2, (uint*)start, length));
                CollectionAssert.AreEqual(afterValidAccess, storage);
            }
            return storage;
        }
    }
}
#endif
