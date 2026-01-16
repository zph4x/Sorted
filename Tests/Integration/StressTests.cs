using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Sorted.Application.Models;
using Sorted.Application.Services;
using Sorted.Core.Entities;
using Sorted.Core.Interfaces;
using Sorted.Infrastructure.IO;

namespace Tests.Integration
{
    [TestFixture]
    public class StressTests
    {
        private static string _stressFilePath;
        private const int ITEM_COUNT = 15000;

        [OneTimeSetUp]
        public static void Setup()
        {
            // Create a large mock STG file
            _stressFilePath = Path.Combine(Path.GetTempPath(), "StressTest.stg");
            
            var items = new List<Item>();
            for (int i = 0; i < ITEM_COUNT; i++)
            {
                items.Add(new Item 
                { 
                    dwGoodsID = i, 
                    szItemName = $"Item_{i}",
                    iAttack = i % 100,
                    szItemDesc = $"Description for item {i} which is quite long to simulate real data payload size."
                });
            }

            using (var writer = new ItemWriter(_stressFilePath))
            {
                writer.Save(items);
            }
        }

        [OneTimeTearDown]
        public static void Cleanup()
        {
            if (File.Exists(_stressFilePath))
                File.Delete(_stressFilePath);
        }

        [Test]
        public void LoadLargeFile_Performance_Check()
        {
            // Goal: Load < 5 seconds (arbitrary reasonable target for 15k items ~15MB)
            var start = DateTime.Now;
            
            using (var reader = new ItemReader(_stressFilePath))
            {
                var items = reader.ReadAllItems();
                Assert.AreEqual(ITEM_COUNT, items.Count);
            }

            var duration = DateTime.Now - start;
            Console.WriteLine($"Load Time: {duration.TotalMilliseconds}ms");
            Assert.Less(duration.TotalSeconds, 5, "Loading 15k items took too long.");
        }

        [Test]
        public async Task LoadLargeFile_WithProgressAndCancellation()
        {
            var cts = new CancellationTokenSource();
            var progress = new Progress<int>(p => Console.WriteLine($"Progress: {p}%"));
            
            var task = Task.Run(() => 
            {
                using (var reader = new ItemReader(_stressFilePath))
                {
                    return reader.ReadAllItems(progress, cts.Token);
                }
            });

            // Cancel halfway
            await Task.Delay(100); 
            cts.Cancel();

            try
            {
                await task;
                Assert.Fail("Should have thrown OperationCanceledException");
            }
            catch (OperationCanceledException)
            {
                // Success
            }
        }

        [Test]
        public async Task ConcurrentSearch_DuringLoad_Simulation()
        {
            // Simulate searching while loading (conceptually, distinct services)
            // Since SearchService needs loaded items, we simulate:
            // 1. Thread A loads items
            // 2. Thread B tries to search an existing (partial) list or just runs concurrent CPU sensitive tasks.
            
            var searchService = new SearchService();
            // Pre-load a small set for search
            var mockItems = Enumerable.Range(0, 5000).Select(i => new Item { dwGoodsID = i, szItemName = $"SearchMe_{i}" }).Cast<IItem>().ToList();
            searchService.IndexItems(mockItems);

            var loadTask = Task.Run(() => 
            {
                // Simulate heavy load
                using (var reader = new ItemReader(_stressFilePath))
                {
                    reader.ReadAllItems();
                }
            });

            var searchTask = Task.Run(async () => 
            {
                for(int i=0; i<10; i++)
                {
                    var criteria = new SearchCriteria { Type = Sorted.Core.Enums.SearchHandle.SEARCH_BY_NAME, SearchTerm = "SearchMe_100" };
                    var result = await searchService.SearchAsync(mockItems, criteria);
                    Assert.IsTrue(result.Any());
                }
            });

            await Task.WhenAll(loadTask, searchTask);
        }
    }
}
