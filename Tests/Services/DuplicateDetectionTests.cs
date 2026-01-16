using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Sorted.Application.Services;
using Sorted.Core.Entities;
using Sorted.Core.Interfaces;

namespace Sorted.Tests.Services
{
    [TestFixture]
    public class DuplicateDetectionTests
    {
        [Test]
        public void FindDuplicates_NoDuplicates_ReturnsEmpty()
        {
            var service = new DuplicateDetectionService();
            var items = new List<IItem>
            {
                new Item { dwGoodsID = 1 },
                new Item { dwGoodsID = 2 }
            };

            var result = service.FindDuplicates(items);

            Assert.IsEmpty(result);
        }

        [Test]
        public void FindDuplicates_SingleDuplicate_ReturnsId()
        {
            var service = new DuplicateDetectionService();
            var items = new List<IItem>
            {
                new Item { dwGoodsID = 1 },
                new Item { dwGoodsID = 1 }, // Duplicate
                new Item { dwGoodsID = 2 }
            };

            var result = service.FindDuplicates(items);

            Assert.AreEqual(1, result.Count());
            Assert.AreEqual(1, result.First());
        }

        [Test]
        public void FindDuplicates_MultipleDuplicates_ReturnsAllIds()
        {
            var service = new DuplicateDetectionService();
            var items = new List<IItem>
            {
                new Item { dwGoodsID = 10 },
                new Item { dwGoodsID = 10 },
                new Item { dwGoodsID = 20 },
                new Item { dwGoodsID = 20 },
                new Item { dwGoodsID = 30 }
            };

            var result = service.FindDuplicates(items).OrderBy(x => x).ToList();

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(10, result[0]);
            Assert.AreEqual(20, result[1]);
        }

        [Test]
        public void FindDuplicates_EmptyList_ReturnsEmpty()
        {
            var service = new DuplicateDetectionService();
            var items = new List<IItem>();

            var result = service.FindDuplicates(items);

            Assert.IsEmpty(result);
        }
    }
}
