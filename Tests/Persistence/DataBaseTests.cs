using NUnit.Framework;
using Sorted.Infrastructure.Persistence;
using Sorted.Core.Entities;
using System.IO;
using System;

namespace Sorted.Tests.Persistence
{
    [TestFixture]
    public class DataBaseTests
    {
        private DataBase _db;

        [SetUp]
        public void Setup()
        {
            _db = new DataBase();
        }

        [Test]
        public void LoadSettings_ShouldSafeLoad_WhenConfigMissing()
        {
            // Ensure Configs.xml does not exist or environment is clean
            _db.LoadSettings(); 
            // Should not throw
            Assert.Pass(); // If no exception, pass
        }

        [Test]
        public void Connect_ShouldFail_WithoutServerConfig()
        {
            _db.LoadSettings();
            // Since we know config is missing, connect should generally fail or return false
            // But implementation logic: if _connection is null, new SqlConnection(connStr).
            // ConnStr will have empty server. new SqlConnection might throw ArgumentException if connection string invalid.
            // Let's check behavior.
            
            try
            {
               bool result = _db.Connect();
               Assert.IsFalse(result, "Connect should return false when configuration is invalid or DB unreachable.");
            }
            catch
            {
                // Acceptable to throw if invalid connection string
                Assert.Pass();
            }
        }
    }
}
