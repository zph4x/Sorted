using System;
using System.IO;
using System.Xml.Serialization;
using Infrastructure.Security;

namespace Infrastructure.Services
{
    public class ConfigService
    {
        private static ConfigService _instance;
        private static readonly object _lock = new object();
        
        private const string ConfigFileName = "Configs.xml";
        private ConfigurationData _configData;

        // Ensure we always have a valid config data object
        private ConfigurationData ConfigData
        {
            get
            {
                if (_configData == null)
                    Load();
                return _configData;
            }
        }

        public static ConfigService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ConfigService();
                        }
                    }
                }
                return _instance;
            }
        }

        private ConfigService()
        {
            // Constructor is private for singleton
        }

        public string DbConnectionString
        {
            get
            {
                string encrypted = ConfigData.EncryptedConnectionString;
                if (string.IsNullOrEmpty(encrypted))
                    return string.Empty;
                
                return SecurityHelper.Decrypt(encrypted);
            }
            set
            {
                string encrypted = SecurityHelper.Encrypt(value);
                ConfigData.EncryptedConnectionString = encrypted;
                Save();
            }
        }

        public string LastExportPath
        {
            get => ConfigData.LastExportPath;
            set
            {
                ConfigData.LastExportPath = value;
                Save();
            }
        }

        public void Load()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
                if (File.Exists(filePath))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(ConfigurationData));
                    using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        _configData = (ConfigurationData)serializer.Deserialize(fs);
                    }
                }
                else
                {
                    _configData = new ConfigurationData();
                }
            }
            catch (Exception)
            {
                // Fallback to defaults if load fails
                _configData = new ConfigurationData();
            }
        }

        public void Save()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
                XmlSerializer serializer = new XmlSerializer(typeof(ConfigurationData));
                
                // Ensure directory exists if we were in a subdirectory (not the case here, usually BaseDirectory exists)
                
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, _configData);
                }
                
                // Hide the file for legacy support / mild obscurity if needed
                FileInfo fi = new FileInfo(filePath);
                if ((fi.Attributes & FileAttributes.Hidden) != FileAttributes.Hidden)
                {
                    fi.Attributes |= FileAttributes.Hidden;
                }
            }
            catch (Exception ex)
            {
                // Log error ideally
                Console.WriteLine("Failed to save config: " + ex.Message);
            }
        }

        // Inner class for XML Serialization
        public class ConfigurationData
        {
            public string EncryptedConnectionString { get; set; }
            public string LastExportPath { get; set; }
        }
    }
}
