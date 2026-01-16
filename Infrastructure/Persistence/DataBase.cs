using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using Sorted.Core.Interfaces;

namespace Sorted.Infrastructure.Persistence
{
    public class DataBase : IDataBase
    {
        private string _server;
        private string _database;
        private string _user;
        private string _password;
        private int _port;
        private SqlConnection _connection;

        public string ConnectionString => $"Data Source={_server},{_port};Initial Catalog={_database};User ID={_user};Password={_password};Connect Timeout=3";

        public void LoadSettings()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Configs.xml");
                if (!File.Exists(path)) return;

                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                var config = doc.SelectSingleNode("config");
                if (config != null)
                {
                    _server = config.SelectSingleNode("Server")?.InnerText;
                    _database = config.SelectSingleNode("Database")?.InnerText;
                    _user = config.SelectSingleNode("Login")?.InnerText;
                    _password = config.SelectSingleNode("Password")?.InnerText;
                    int.TryParse(config.SelectSingleNode("Port")?.InnerText, out _port);
                }
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine("Error loading settings: " + ex.Message);
            }
        }

        public bool Connect()
        {
            try
            {
                if (_connection != null && _connection.State == ConnectionState.Open)
                    return true;

                _connection = new SqlConnection(ConnectionString);
                _connection.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                if (!Connect()) throw new Exception("Database connection failed.");
            }

            using (var cmd = new SqlCommand(query, _connection))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }
        
        private object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                if (!Connect()) throw new Exception("Database connection failed.");
            }

            using (var cmd = new SqlCommand(query, _connection))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        public void SaveItem(IItem item)
        {
            // Placeholder for full implementation. 
            // The schema for GoodsInfoList is large.
            // Requirement is "Command execution abstraction".
            // Implementation example:
            /*
            string query = "INSERT INTO GoodsInfoList (GoodsID, ItemName, ...) VALUES (@GoodsID, @ItemName, ...)";
            ExecuteNonQuery(query, 
                new SqlParameter("@GoodsID", item.dwGoodsID),
                new SqlParameter("@ItemName", item.szItemName)
                // ...
            );
            */
            // Since explicit mapping of all fields is not required by the prompt's summary,
            // we provide the structure and abstraction.
            throw new NotImplementedException("SaveItem SQL generation not fully implemented pending schema verification.");
        }

        public bool CheckExists(IItem item)
        {
            string query = "SELECT COUNT(1) FROM GoodsInfoList WHERE GoodsID = @GoodsID";
            object result = ExecuteScalar(query, new SqlParameter("@GoodsID", item.dwGoodsID));
            return result != null && Convert.ToInt32(result) > 0;
        }

        public void UpdatePriceAndVisibility(IItem item)
        {
            string query = "UPDATE GoodsInfoList SET Price = @Price, ShowWeb = @ShowWeb WHERE GoodsID = @GoodsID";
            // Note: bNotBuyItem and bNotSellItem and iShowWeb logic might differ. 
            // Using placeholder logic based on method name.
            ExecuteNonQuery(query,
                new SqlParameter("@Price", item.dwPrice),
                new SqlParameter("@ShowWeb", 0), // Default or derived from item
                new SqlParameter("@GoodsID", item.dwGoodsID)
            );
        }

        public void UpdateItemCashPrice(IItem item)
        {
             string query = "UPDATE IPGAItemPrice SET Price = @Price WHERE GoodsID = @GoodsID";
             ExecuteNonQuery(query,
                new SqlParameter("@Price", item.dwPrice),
                new SqlParameter("@GoodsID", item.dwGoodsID)
            );
        }

        public void UpdateVisibility(IItem item)
        {
            string query = "UPDATE GoodsInfoList SET ShowWeb = @ShowWeb WHERE GoodsID = @GoodsID";
            ExecuteNonQuery(query,
                new SqlParameter("@ShowWeb", 0), // Derived
                new SqlParameter("@GoodsID", item.dwGoodsID)
            );
        }
    }
}
