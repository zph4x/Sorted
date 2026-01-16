using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Sorted.Application.Services;
using Sorted.Core.Entities;
using Sorted.Core.Interfaces;

namespace Sorted.Tests.Services
{
    [TestFixture]
    public class SqlGeneratorTests
    {
        [Test]
        public void GenerateInsert_IncludesDeleteHeader()
        {
            var generator = new SqlGenerator();
            var items = new List<IItem> { new Item { dwGoodsID = 1 } };

            var sql = generator.GenerateGoodsInfoListInsert(items);

            Assert.IsTrue(sql.Contains("DELETE FROM GoodsInfoList"));
        }

        [Test]
        public void GenerateInsert_EscapesOutput()
        {
            var generator = new SqlGenerator();
            var item = new Item { dwGoodsID = 1, szItemName = "O'Neil", szItemDesc = "Hunter's Bow" };
            var sql = generator.GenerateGoodsInfoListInsert(new[] { item });

            // Expect 'O''Neil' and 'Hunter''s Bow'
            Assert.IsTrue(sql.Contains("'O''Neil'"));
            Assert.IsTrue(sql.Contains("'Hunter''s Bow'"));
        }

        [Test]
        public void GenerateInsert_BatchesCorrectly()
        {
            var generator = new SqlGenerator();
            var items = new List<IItem>();
            // creates 250 items. expected batches: 100, 100, 50.
            for (int i = 0; i < 250; i++)
            {
                items.Add(new Item { dwGoodsID = i, szItemName = "Item" + i });
            }

            var sql = generator.GenerateGoodsInfoListInsert(items);

            // "INSERT INTO GoodsInfoList" should appear 3 times
            int insertCount = sql.Split(new[] { "INSERT INTO GoodsInfoList" }, StringSplitOptions.None).Length - 1;
            Assert.AreEqual(3, insertCount, "Should have 3 INSERT statements");

            // "GO" count: 
            // 1 after DELETE
            // 1 after first batch
            // 1 after second batch
            // 1 after third batch
            // Total 4 GO commands?
            // Verify logic in SqlGenerator:
            // sb.AppendLine("GO"); (Header)
            // Loop: sb.AppendLine("GO"); (End of batch)
            // So 1 + 3 = 4.
            
            int goCount = sql.Split(new[] { "GO" }, StringSplitOptions.None).Length - 1;
            Assert.AreEqual(4, goCount, "Should have 4 GO commands");
        }
    }
}
