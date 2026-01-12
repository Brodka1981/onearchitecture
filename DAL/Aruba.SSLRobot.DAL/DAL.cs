using Aruba.DAL.Common;
using Aruba.SSLRobot.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.SSLRobot.DAL
{
    public class DbProviderFactory
    {
        public DbConnection CreateConnection()
        {
            return new MySql.Data.MySqlClient.MySqlConnection();
        }
    }

    public class DbProviderFactories
    {
        public static DbProviderFactory GetFactory(string providerInvariantName)
        {
            return new DbProviderFactory();
        }
    }

    public class DAL : DalBase
    {
        public enum InsertUpdateResult : int
        {
            None = 0,
            Insert = 1,
            Update = 2,
        }

        public DAL() : base("ArubaSSLRobot")
        {

        }

        public async Task<Domain> GetDomainAsync(string domainName, int csrId)
        {
            var dbProviderFactory = DbProviderFactories.GetFactory(base.ProviderName);
            using (DbConnection connection = dbProviderFactory.CreateConnection())
            {
                connection.ConnectionString = base.ConnectionString;
                connection.Open();
                return await GetDomainAsync(domainName, csrId, connection);
            }
        }

        private async Task<Domain> GetDomainAsync(string domainName, int csrId, DbConnection connection, DbTransaction transaction = null)
        {
            Domain domain = null;

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"select domain_name from domains where domain_name = @domain_name";
                command.Transaction = transaction;
                command.AddParameter("@domain_name", domainName);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                        domain = new Domain() { DomainName = reader.GetString(0) };
                }
                if (domain != null)
                    domain.CSR = await GetCSRAsync(domainName, csrId, connection);
            }
            return domain;
        }

        private async Task<CSR> GetCSRAsync(string domainName, int csrId, DbConnection connection, DbTransaction transaction = null)
        {
            CSR csr = null;

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"select id, password, private_encrypted_key, csr, request_date, cn, c, st, l, o, ou, domain_domain_name
                    from csrs  where domain_domain_name = @domain_domain_name";

                if (csrId > 0)
                    command.CommandText += " and id = @id";

                command.Transaction = transaction;
                if (csrId > 0)
                    command.AddParameter("@id", csrId);
                command.AddParameter("@domain_domain_name", domainName);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        csr = new CSR();
                        csr.domain_domain_name = reader.GetString(reader.GetOrdinal("domain_domain_name"));
                        csr.id = reader.GetInt32(reader.GetOrdinal("id"));
                        csr.password = reader.GetString(reader.GetOrdinal("password"));
                        csr.private_encrypted_key = reader.GetString(reader.GetOrdinal("private_encrypted_key"));
                        csr.csr = reader.GetString(reader.GetOrdinal("csr"));
                        csr.request_date = reader.GetDateTime(reader.GetOrdinal("request_date"));
                        // reader.GetString(reader.GetOrdinal("cn")); Use domain_domain_name insted of limited CN
                        csr.cn = "*." + reader.GetString(reader.GetOrdinal("domain_domain_name")).TrimStart('*').TrimStart('.');
                        csr.c = reader.GetString(reader.GetOrdinal("c"));
                        csr.st = reader.GetString(reader.GetOrdinal("st"));
                        csr.l = reader.GetString(reader.GetOrdinal("l"));
                        csr.o = reader.GetString(reader.GetOrdinal("o"));
                        csr.ou = reader.GetString(reader.GetOrdinal("ou"));
                    }
                }
                if (csr != null)
                {
                    csr.crt = await GetCRTAsync(csrId, connection);
                    // if case empty cn
                    if (string.IsNullOrEmpty(csr?.cn ?? "") || csr?.cn == "*.")
                        csr.cn = "*." + domainName;
                }
               
            }
            return csr;
        }

        private async Task<CRT> GetCRTAsync(int csrId, DbConnection connection, DbTransaction transaction = null)
        {
            CRT crt = null;

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"select 
                        id,
                        pem,
                        pfx_export_password,
                        pfx
                    from crts where csr_id = @csr_id";

                command.Transaction = transaction;
                command.AddParameter("@csr_id", csrId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        crt = new CRT();
                        crt.id = reader.GetInt32(reader.GetOrdinal("id"));
                        crt.csr_id = csrId;
                        crt.pem = reader.GetString(reader.GetOrdinal("pem"));
                        crt.pfx_export_password = reader.GetString(reader.GetOrdinal("pfx_export_password"));
                        crt.pfx = reader.GetString(reader.GetOrdinal("pfx"));
                    }
                }
            }
            return crt;
        }

        public async Task<InsertUpdateResult> Insert_CSR(CSR csr)
        {
            var dbProviderFactory = DbProviderFactories.GetFactory(base.ProviderName);
            using (DbConnection connection = dbProviderFactory.CreateConnection())
            {
                connection.ConnectionString = base.ConnectionString;
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    var rowsAffected = await Insert_Ignore_Domain(csr.domain_domain_name, connection, transaction);
                    rowsAffected = await Insert_CSR(csr, connection, transaction);
                    transaction.Commit();
                    return (InsertUpdateResult)rowsAffected;
                }
            }
        }

        private async Task<InsertUpdateResult> Insert_Ignore_Domain(string domainName, DbConnection connection, DbTransaction transaction = null)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "insert ignore into domains (domain_name) values (@domain_name)";
                command.AddParameter("@domain_name", domainName);
                var rowsAffected = await command.ExecuteNonQueryAsync();
                return (InsertUpdateResult)rowsAffected;
            }
        }

        private async Task<InsertUpdateResult> Insert_CSR(CSR csr, DbConnection connection, DbTransaction transaction = null)
        {
            using (var command = connection.CreateCommand())
            {
                var cnToDb = csr.cn.Substring(0, csr.cn.Length >= 63 ? 63 : csr.cn.Length);
                try
                {
                    command.Transaction = transaction;
                    command.CommandText = "insert into csrs (password, private_encrypted_key, csr, request_date, cn, c, st, l, o, ou, domain_domain_name) " +
                        "values (@password, @private_encrypted_key, @csr, @request_date, @cn, @c, @st, @l, @o, @ou, @domain_domain_name)";
                    var idParameter = command.AddParameter("id", csr.id, ParameterDirection.InputOutput);
                   
                    command.AddParameter("csr", csr.csr);
                    command.AddParameter("password", csr.password);
                    command.AddParameter("private_encrypted_key", csr.private_encrypted_key);
                    command.AddParameter("request_date", csr.request_date);
                    command.AddParameter("cn", cnToDb);
                    command.AddParameter("c", csr.c);
                    command.AddParameter("st", csr.st);
                    command.AddParameter("l", csr.l);
                    command.AddParameter("o", csr.o);
                    command.AddParameter("ou", csr.ou);
                    command.AddParameter("domain_domain_name", csr.domain_domain_name);

                    var rowsAffected = await command.ExecuteNonQueryAsync();

                    csr.id = (int)(command as MySql.Data.MySqlClient.MySqlCommand).LastInsertedId;

                    return (InsertUpdateResult)rowsAffected;
                }
                catch (Exception ex)
                {
                    // Log the exception or handle it as needed
                    throw (new Exception($"Error during inserting CSR for CN:{cnToDb} DomainName:{csr.domain_domain_name} {ex?.Message ?? ""}", ex));
                }
            }
        }

        public async Task<InsertUpdateResult> Insert_CRT(CRT crt)
        {
            var dbProviderFactory = DbProviderFactories.GetFactory(base.ProviderName);
            using (DbConnection connection = dbProviderFactory.CreateConnection())
            {
                connection.ConnectionString = base.ConnectionString;
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    var rowsAffected = await Insert_CRT(crt, connection, transaction);

                    transaction.Commit();

                    return (InsertUpdateResult)rowsAffected;
                }
            }
        }

        private async Task<InsertUpdateResult> Insert_CRT(CRT crt, DbConnection connection, DbTransaction transaction = null)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "insert into crts (csr_id, pem, pfx, pfx_export_password) values (@csr_id, @pem, @pfx, @pfx_export_password)";

                command.AddParameter("@csr_id", crt.csr_id);
                command.AddParameter("@pem", crt.pem);
                command.AddParameter("@pfx", crt.pfx);
                command.AddParameter("@pfx_export_password", crt.pfx_export_password);

                var rowsAffected = await command.ExecuteNonQueryAsync();

                crt.id = (int)(command as MySql.Data.MySqlClient.MySqlCommand).LastInsertedId;

                return (InsertUpdateResult)rowsAffected;
            }
        }
    }
}