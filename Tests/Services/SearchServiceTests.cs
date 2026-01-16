using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Sorted.Application.Models;
using Sorted.Application.Services;
using Sorted.Core.Entities;
using Sorted.Core.Interfaces;

namespace Sorted.Tests.Services
{
    [TestFixture]
    public class SearchServiceTests
    {
        [Test]
        public void IndexItems_BuildsDictionary()
        {
            var service = new SearchService();
            var items = new List<IItem>
            {
                new Item { dwGoodsID = 101, szItemName = "Sword" },
                new Item { dwGoodsID = 202, szItemName = "Shield" }
            };

            service.IndexItems(items);

            var result = service.GetItem(101);
            Assert.IsNotNull(result);
            Assert.AreEqual("Sword", result.szItemName);

            Assert.IsNull(service.GetItem(999));
        }

        [Test]
        public void Search_ByCharacter_FiltersCorrectly()
        {
            var service = new SearchService();
            var item1 = new Item { dwGoodsID = 1, dwCharType = 1, szItemName = "Item1" }; // Mask 0x1
            var item2 = new Item { dwGoodsID = 2, dwCharType = 2, szItemName = "Item2" }; // Mask 0x2
            var item3 = new Item { dwGoodsID = 3, dwCharType = 3, szItemName = "Item3" }; // Mask 0x3 (1 | 2)

            var list = new List<IItem> { item1, item2, item3 };

            // Search for bit 1
            var criteria = new SearchCriteria { Type = SearchType.ByCharacter, CharacterFilter = 1 };
            var result = service.Search(list, criteria).ToList();

            // Should match item1 (1) and item3 (3 has 1)
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Any(x => x.dwGoodsID == 1));
            Assert.IsTrue(result.Any(x => x.dwGoodsID == 3));
            Assert.IsFalse(result.Any(x => x.dwGoodsID == 2));
        }

        [Test]
        public void Search_ByName_IgnoreCase()
        {
            var service = new SearchService();
            var list = new List<IItem> 
            { 
                new Item { dwGoodsID = 1, szItemName = "Excalibur" },
                new Item { dwGoodsID = 2, szItemName = "Katana" }
            };

            var criteria = new SearchCriteria { Type = SearchType.ByName, SearchTerm = "cali" };
            var result = service.Search(list, criteria).ToList();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Excalibur", result[0].szItemName);
        }

        [Test]
        public void Search_ById_ExactMatch()
        {
            var service = new SearchService();
            var list = new List<IItem> 
            { 
                new Item { dwGoodsID = 101 }, 
                new Item { dwGoodsID = 1012 } 
            };

            var criteria = new SearchCriteria { Type = SearchType.ById, SearchTerm = "101" };
            var result = service.Search(list, criteria).ToList();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(101, result[0].dwGoodsID);
        }
    }
}
