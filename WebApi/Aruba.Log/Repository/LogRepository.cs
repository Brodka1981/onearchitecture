using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Log
{
    public class LogRepository : ILogRepository
    {
        private readonly string _connectionString;        
        MySqlConnection _conn = null;

        public LogRepository(string connectionString)
        {
            _connectionString = connectionString; //System.Configuration.ConfigurationManager.ConnectionStrings["workflowlogdb"].ConnectionString;

            if (string.IsNullOrEmpty(_connectionString))
                throw new Exception("ConnectionString \"`workflowlogdb`\" not found.");
        }

        /// <summary>
        /// Load default config
        /// </summary>
        /// <returns>List of ConfigLog</returns>
        public List<ConfigLog> GetConfigXML()
        {
            var result = new List<ConfigLog>();

            try
            {
                using (_conn = new MySqlConnection(_connectionString))
                {
                    _conn.Open();
                    string sql = "SELECT * FROM configlog WHERE Enable = 1";
                    using (var cmd = new MySqlCommand(sql, _conn))
                    {                        
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var item = new ConfigLog();
                                    item.AppenderName = reader.GetString("AppenderName");
                                    item.ConfigXML = reader.GetString("ConfigXML");

                                    result.Add(item);
                                }
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new LoggingInitializationException(ex.Message);
            }
            finally
            {
                _conn.Close();
            }

        }

        

        /// <summary>
        /// Load default config
        /// </summary>
        /// <param name="AppenderName"></param>
        /// <returns>List of ConfigLog</returns>
        public List<ConfigLog> GetConfigXML(string appenderName)
        {
            var result = new List<ConfigLog>();

            try
            {
                using (_conn = new MySqlConnection(_connectionString))
                {
                    _conn.Open();
                    string sql = "SELECT * FROM configlog WHERE Enable = 1" +
                        " AND AppenderName = ?AppenderName" +
                        " AND (StartDate >= ?StartDate AND EndDate <= ?EndDate";
                    using (var cmd = new MySqlCommand(sql, _conn))
                    {                        
                        cmd.Parameters.Add("?AppenderName", MySqlDbType.String, 50).Value = appenderName;
                        cmd.Parameters.Add("?StartDate", MySqlDbType.DateTime).Value = DateTime.Now;
                        cmd.Parameters.Add("?EndDate", MySqlDbType.DateTime).Value = DateTime.Now;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var item = new ConfigLog();
                                    item.AppenderName = reader.GetString("AppenderName");
                                    item.ConfigXML = reader.GetString("ConfigXML");

                                    result.Add(item);
                                }
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new LoggingInitializationException(ex.Message);
            }
            finally
            {
                _conn.Close();
            }
        }

        public virtual void Dispose()
        {
            GC.SuppressFinalize(this);
        }

    }

    public class ConfigLog
    {        
        public string AppenderName { get; set; }
        public string ConfigXML { get; set; }
        public bool DefaultConfig { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
