using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Sorted.Core.Entities;
using Sorted.Infrastructure.IO;

namespace Sorted.Tests.Performance
{
    [TestFixture]
    public class MemoryLeakTests
    {
        private string _testFilePath;

        [SetUp]
        public void Setup()
        {
            _testFilePath = Path.GetTempFileName();
            // Create a dummy file with some data
            var items = new List<Item>();
            for (int i = 0; i < 100; i++)
            {
                items.Add(new Item { dwGoodsID = i, szItemName = "Item " + i });
            }
            using (var writer = new ItemWriter(_testFilePath))
            {
                writer.Save(items);
            }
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
        public void OpenCloseCycles_NoExceptionsAndCompletes()
        {
            // Simulate 50 open/close cycles
            // We can't strictly assert memory usage easily in unit tests without external tools,
            // but we can ensure it runs to completion without OOM or handles exhaustion.
            
            for (int i = 0; i < 50; i++)
            {
                using (var reader = new ItemReader(_testFilePath))
                {
                    var items = reader.ReadAllItems();
                    Assert.AreEqual(100, items.Count);
                }
                
                // Optional: Force GC to verify disposability (though not always recommended for unit tests, useful for leak checks)
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            
            Assert.Pass("Completed 50 cycles successfully.");
        }
    }
}
