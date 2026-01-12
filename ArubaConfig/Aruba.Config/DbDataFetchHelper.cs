using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Aruba.Config
{
    internal class DbDataFetchHelper
    {
        readonly DbProviderFactory dbProviderFactory;
        readonly string dbConnectionString;

        public DbDataFetchHelper(string dbConnectionString, string dbProviderName)
        {
            if (String.IsNullOrEmpty(dbConnectionString))
            {
                throw new ArgumentNullException("dbConnectionString");
            }
            if (String.IsNullOrEmpty(dbProviderName))
            {
                throw new ArgumentNullException("dbProviderName");
            }
            this.dbConnectionString = dbConnectionString;
            this.dbProviderFactory = DbProviderFactories.GetFactory(dbProviderName);
        }

        public void FetchData<T>(string query, ICollection<T> result, Func<DbDataReader, T> mapper)
        {
            if (String.IsNullOrEmpty(query))
            {
                throw new ArgumentNullException("query");
            }
            if (result == null)
            {
                throw new ArgumentNullException("result");
            }
            if (mapper == null)
            {
                throw new ArgumentNullException("mapper");
            }
            using (var connection = this.dbProviderFactory.CreateConnection())
            {
                connection.ConnectionString = this.dbConnectionString;
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    try
                    {
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                result.Add(mapper(reader));
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
        }

        public void FetchDataWithIndex<TIndex, TElement>(string query, IDictionary<TIndex, TElement> result, Func<DbDataReader, TElement> mapper, Func<TElement, TIndex> indexer)
        {
            if (String.IsNullOrEmpty(query))
            {
                throw new ArgumentNullException("query");
            }
            if (result == null)
            {
                throw new ArgumentNullException("result");
            }
            if (mapper == null)
            {
                throw new ArgumentNullException("mapper");
            }
            if (indexer == null)
            {
                throw new ArgumentNullException("indexer");
            }
            using (var connection = this.dbProviderFactory.CreateConnection())
            {
                connection.ConnectionString = this.dbConnectionString;
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = query;
                    try
                    {
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var element = mapper(reader);
                                var elementIndex = indexer(element);
                                if (!result.ContainsKey(elementIndex))
                                    result.Add(elementIndex, element);
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
        }
    }
}