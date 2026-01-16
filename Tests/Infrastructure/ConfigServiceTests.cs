using System;
using System.IO;
using Infrastructure.Services;
using NUnit.Framework;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class ConfigServiceTests
    {
        private string _configPath;

        [SetUp]
        public void Setup()
        {
            // ConfigService uses Configs.xml in BaseDirectory.
            // We should back it up if it exists, or just accept we are overwriting it in the test environment (dev/test).
            // For safety in this environment, let's delete it if it exists to start fresh.
            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs.xml");
            if (File.Exists(_configPath))
            {
                File.Delete(_configPath);
            }
            
            // Re-initialize or reset singleton if possible? 
            // Since it's a singleton, we can't easily reset it without reflection or adding a Reset method.
            // For this test, we accept the singleton state but we can reload it.
            // Force a reload by calling Load explicitly if we want to ensure clean state from disk, 
            // but the instance fields persist.
            
            // Let's modify the ConfigService to allow better testing or just test the public API behavior.
            ConfigService.Instance.LastExportPath = null;
            ConfigService.Instance.DbConnectionString = null;
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_configPath))
            {
                File.Delete(_configPath);
            }
        }

        [Test]
        public void Test_SavedValues_Persist()
        {
            // Arrange
            string expectedPath = @"C:\Test\Export";
            string expectedConn = "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";

            // Act
            ConfigService.Instance.LastExportPath = expectedPath;
            ConfigService.Instance.DbConnectionString = expectedConn;
            
            // Force Load from disk to simulate app restart? 
            // We can't easily nullify the instance, but we can call Load() to refresh from disk.
            // However, Load() reads from disk into the current instance.
            ConfigService.Instance.Load();

            // Assert
            Assert.AreEqual(expectedPath, ConfigService.Instance.LastExportPath);
            Assert.AreEqual(expectedConn, ConfigService.Instance.DbConnectionString);
        }

        [Test]
        public void Test_ConnectionString_IsEncryptedOnDisk()
        {
            // Arrange
            string plainConn = "SecretConnectionString";
            ConfigService.Instance.DbConnectionString = plainConn;

            // Act
            // Read the file raw
            Assert.IsTrue(File.Exists(_configPath), "Config file should exist after saving");
            string fileContent = File.ReadAllText(_configPath);

            // Assert
            Assert.IsFalse(fileContent.Contains(plainConn), "Plain text connection string should not be in the file");
            Assert.IsTrue(fileContent.Contains("EncryptedConnectionString"), "Should contain xml tag");
        }
        
        [Test]
        public void Test_Legacy_HiddenAttribute()
        {
            // Arrange
            ConfigService.Instance.LastExportPath = "Test"; // Triggers Save

            // Act
            FileInfo fi = new FileInfo(_configPath);

            // Assert
            Assert.IsTrue((fi.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden, "File should have Hidden attribute");
        }
    }
}
