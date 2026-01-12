using Aruba.DAL.Common;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.DNS.DAL
{
    public abstract class MySqlDalBase : DalBase
    {
        public MySqlDalBase(string configName)
            : base(configName)
        { }


        protected void DataReaderWrapper(string query, MySqlParameter parameter, Action<MySqlDataReader> action)
        {
            DataReaderWrapper(query, new List<MySqlParameter> { parameter }, action);
        }

        protected void DataReaderWrapper(string query, Action<MySqlDataReader> action)
        {
            DataReaderWrapper(query, new List<MySqlParameter>(), action);
        }

        protected void DataReaderWrapper(string query, List<MySqlParameter> parameters, Action<MySqlDataReader> action)
        {
            ConnectionWrapper(query, new MySqlConnection(base.ConnectionString),
                conn =>
                {
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        foreach (var param in parameters)
                            cmd.Parameters.Add(param);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                action.Invoke(reader);
                        }
                    }
                    return query;
                });
        }

        protected void ConnectionWrapper(string query, MySqlConnection connection, Func<MySqlConnection, string> action)
        {
            using (var cnn = connection)
            {
                cnn.Open();
                action.Invoke(cnn);
                cnn.Close();
            }
        }

        protected void ExecuteSqlWrapper(string query, List<MySqlParameter> parameters)
        {
            ConnectionWrapper(query, new MySqlConnection(base.ConnectionString),
                conn =>
                {
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        foreach (var param in parameters)
                            cmd.Parameters.Add(param);

                        cmd.ExecuteNonQuery();
                    }
                    return query;
                });
        }
    }
}
