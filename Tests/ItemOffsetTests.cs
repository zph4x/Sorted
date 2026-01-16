using System;
using NUnit.Framework;
using Sorted.Core.Constants;

namespace Sorted.Tests
{
    [TestFixture]
    public class ItemOffsetTests
    {
        [Test]
        public void ValidateHeaderAndRecordSize()
        {
            Assert.AreEqual(8, ItemOffsets.HEADER_SIZE, "Header size should be 8 bytes");
            Assert.AreEqual(935, ItemOffsets.RECORD_SIZE, "Record size should be 935 bytes (0x3A7)");
        }

        [Test]
        public void ValidateOffsetIntegrity()
        {
            // Verify critical offsets match the specification
            Assert.AreEqual(0x0, ItemOffsets.dwGoodsID);
            Assert.AreEqual(0x4, ItemOffsets.szItemName);
            Assert.AreEqual(0x68, ItemOffsets.szItemDesc);
            Assert.AreEqual(0x1F8, ItemOffsets.eItemKind);
            Assert.AreEqual(0x32A, ItemOffsets.eMoneyType);
            
            // Verify relative distances
            Assert.AreEqual(100, ItemOffsets.szItemDesc - ItemOffsets.szItemName, "szItemName should take 100 bytes space");
            
            // I'll test defined offsets.
            Assert.AreEqual(0x200, ItemOffsets.dwCharType);
            Assert.AreEqual(0x210, ItemOffsets.dwSlotPosition);
            Assert.AreEqual(0x32E, ItemOffsets.dwPrice);
            Assert.AreEqual(0x3A6, ItemOffsets.cEnchantGrade);
            
            // Verify last field fits in record
            // cEnchantGrade is 1 byte at 0x3A6.
            // 0x3A6 + 1 = 0x3A7 = 935.
            Assert.IsTrue(ItemOffsets.cEnchantGrade + 1 <= ItemOffsets.RECORD_SIZE);
        }
    }
}
