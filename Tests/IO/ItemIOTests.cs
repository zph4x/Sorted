using NUnit.Framework;
using Sorted.Core.Entities;
using Sorted.Core.Constants;
using Sorted.Infrastructure.IO;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace Sorted.Tests.IO
{
    [TestFixture]
    public class ItemIOTests
    {
        private string _testFilePath;

        [SetUp]
        public void Setup()
        {
            _testFilePath = Path.GetTempFileName();
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        [Test]
        public void ReadHeader_ValidFile_ReturnsCount()
        {
            // Arrange
            using (var writer = new BinaryWriter(File.Open(_testFilePath, FileMode.Open)))
            {
                writer.Write(5); // Count
                writer.Write(0); // Header padding to 8 bytes
                // Data not needed for just reading header
            }

            // Act
            using (var reader = new ItemReader(_testFilePath))
            {
                int count = reader.ReadHeader();

                // Assert
                Assert.AreEqual(5, count);
            }
        }

        [Test]
        public void RoundTrip_ReadWrite_PreservesData()
        {
            // Arrange
            var originalItem = new Item
            {
                dwGoodsID = 1001,
                szItemName = "Test Sword",
                szItemDesc = "A sword for testing purposes.",
                eItemKind = Core.Enums.GCITEM_KIND.GIK_EQUIP, // Random enum
                iAttack = 50,
                iDefence = 10,
                dwPrice = 500,
                iNeedItemAND = new int[] { 1, 2, 3, 4, 5 },
                iNeedItemOR = new int[] { 6, 7, 8, 9, 10 }
            };

            var items = new List<Item> { originalItem };

            // Act: Write to file
            using (var writer = new ItemWriter(_testFilePath))
            {
                writer.Save(items);
            }

            // Act: Read back
            List<Item> readItems;
            using (var reader = new ItemReader(_testFilePath))
            {
                readItems = reader.ReadAllItems();
            }

            // Assert
            Assert.AreEqual(1, readItems.Count);
            var readItem = readItems[0];

            Assert.AreEqual(originalItem.dwGoodsID, readItem.dwGoodsID);
            Assert.AreEqual(originalItem.szItemName, readItem.szItemName);
            Assert.AreEqual(originalItem.szItemDesc, readItem.szItemDesc);
            Assert.AreEqual(originalItem.iAttack, readItem.iAttack);
            Assert.AreEqual(originalItem.iDefence, readItem.iDefence);
            Assert.AreEqual(originalItem.dwPrice, readItem.dwPrice);
            
            // Check arrays
            CollectionAssert.AreEqual(originalItem.iNeedItemAND, readItem.iNeedItemAND);
            CollectionAssert.AreEqual(originalItem.iNeedItemOR, readItem.iNeedItemOR);
        }

        [Test]
        public void WriteItem_InPlace_UpdatesField()
        {
            // Arrange
            var originalItems = new List<Item>
            {
                new Item { dwGoodsID = 1, szItemName = "Item 1" },
                new Item { dwGoodsID = 2, szItemName = "Item 2" }
            };

            using (var writer = new ItemWriter(_testFilePath))
            {
                writer.Save(originalItems);
            }

            // Act: Update Item 2 in-place
            var updateItem = new Item { dwGoodsID = 999, szItemName = "Updated Item 2" }; // Assuming we overwrite ALL fields
            // Note: ItemWriter.WriteItem overwrites ALL fields of the item at that index
            
            using (var writer = new ItemWriter(_testFilePath))
            {
                writer.WriteItem(updateItem, 1); // Index 1
            }

            // Assert
            using (var reader = new ItemReader(_testFilePath))
            {
                var items = reader.ReadAllItems();
                Assert.AreEqual(2, items.Count);
                Assert.AreEqual(1, items[0].dwGoodsID); // Unchanged
                Assert.AreEqual(999, items[1].dwGoodsID); // Updated
                Assert.AreEqual("Updated Item 2", items[1].szItemName);
            }
        }
        
        [Test]
        public void FileSize_Verification()
        {
             // Arrange
            var items = new List<Item> { new Item(), new Item() }; // 2 items

            // Act
            using (var writer = new ItemWriter(_testFilePath))
            {
                writer.Save(items);
            }

            // Assert
            long expectedSize = ItemOffsets.HEADER_SIZE + (items.Count * ItemOffsets.RECORD_SIZE);
            Assert.AreEqual(expectedSize, new FileInfo(_testFilePath).Length, "File size should match Header + Count * RecordSize");
        }
    }
}
