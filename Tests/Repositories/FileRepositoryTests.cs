using NUnit.Framework;
using Sorted.Infrastructure.Repositories;
using Sorted.Core.Entities;
using Sorted.Core.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Sorted.Tests.Repositories
{
    [TestFixture]
    public class FileRepositoryTests
    {
        private StgFileRepository _repo;
        private string _tempFile;

        [SetUp]
        public void Setup()
        {
            _repo = new StgFileRepository();
            _tempFile = Path.GetTempFileName();
        }

        [TearDown]
        public void Teardown()
        {
            if (File.Exists(_tempFile))
                File.Delete(_tempFile);
        }

        [Test]
        public void SaveAndLoad_ShouldPreserveData()
        {
            // Arrange
            var items = new List<IItem>();
            var item = new Item { dwGoodsID = 123, szItemName = "TestItem", eItemKind = Core.Enums.GCITEM_KIND.GIK_NORMAL };
            items.Add(item);

            // Act
            _repo.SaveItems(_tempFile, items);
            
            // Assert
            var loaded = new List<IItem>(_repo.LoadItems(_tempFile));
            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual(123, loaded[0].dwGoodsID);
            Assert.AreEqual("TestItem", loaded[0].szItemName);
        }

        [Test]
        public void LoadItems_ShouldThrow_WhenFileMissing()
        {
            Assert.Throws<FileNotFoundException>(() => _repo.LoadItems("non_existent_file.stg").ToList());
        }
    }
}
