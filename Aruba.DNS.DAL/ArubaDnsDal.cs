using Aruba.DNS.DAL.Entities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.DNS.DAL.Extensions;
using Aruba.DNS.DAL.Utilities;

namespace Aruba.DNS.DAL
{
    public class ArubaDnsDAL : MySqlDalBase
    {
        public ArubaDnsDAL()
            : base("ArubaDns")
        { }

        public Domain GetDomain(int domainId)
        {
            Domain result = null;

            var sql = @"
				SELECT 
					last_modify,
					domain_id,
					domain,
					owner_id,
					type_zone,
					status,
					path_zone,
					serial,
					dns1,
					dns2,
					dns3,
					last_pid,
					last_filezone_ok,
					mod_from,
					ts,
					terzoliv_id,
					dns4
				FROM domains
				WHERE domain_id = ?DomainId
				";

            DataReaderWrapper(sql,
                new List<MySqlParameter>
				{
					new MySqlParameter("?DomainId", MySqlDbType.Int32){ Value=domainId}
				},
                reader =>
                {
                    result = new Domain();

                    result.last_modify = (DateTime?)reader.GetSafe("last_modify");
                    result.domain_id = reader.GetInt32("domain_id");
                    result.domain = reader.GetString("domain");
                    result.owner_id = (int?)reader.GetSafe("owner_id");
                    result.type_zone = reader.GetString("type_zone");
                    result.status = reader.GetString("status");
                    result.path_zone = reader.GetString("path_zone");
                    result.serial = (ulong?)reader.GetSafe("serial");
                    result.dns1 = reader.GetString("dns1");
                    result.dns2 = reader.GetString("dns2");
                    result.dns3 = reader.GetString("dns3");
                    result.last_pid = (long?)reader.GetSafe("last_pid");
                    result.last_filezone_ok = reader.GetString("last_filezone_ok");
                    result.mod_from = (string)reader.GetSafe("mod_from");
                    result.ts = reader.GetDateTime("ts");
                    result.terzoliv_id = (long?)reader.GetSafe("terzoliv_id");
                    result.dns4 = reader.GetString("dns4");
                });

            return result;
        }

        public Record GetRecord(long recordId)
        {
            Record result = null;

            var sql = @"
				SELECT 
					domain_id,
					host,
					type,
					val,
					record_id
				FROM records
				WHERE record_id = ?RecordId
				";

            DataReaderWrapper(sql,
                new List<MySqlParameter>
				{
					new MySqlParameter("?RecordId", MySqlDbType.Int64){ Value = recordId }
				},
                reader =>
                {
                    result = new Record();

                    result.domain_id = reader.GetInt32("domain_id");
                    result.host = reader.GetString("host");
                    result.type = (string)reader.GetSafe("type");
                    result.val = (string)reader.GetSafe("val");
                    result.record_id = reader.GetInt64("record_id");
                });

            return result;
        }

        public string[] GetDefaultHostFormats(string domain)
        {
            var result = new List<string>();

            var sql = @"
				SELECT HostFormat FROM DefaultReverseHostFormats f
				LEFT JOIN DefaultReverseHostFormatMappings m ON m.HostFormatId = f.HostFormatId
				LEFT JOIN domains d ON d.domain_id = m.domain_id
				WHERE d.domain = ?domain
				";

            DataReaderWrapper(sql,
                new List<MySqlParameter>
				{
					new MySqlParameter("?domain", MySqlDbType.VarChar){ Value = domain }
				},
                reader =>
                {
                    result.Add(reader.GetString("HostFormat"));
                });


            if (!result.Any())
            {
                sql = @"SELECT HostFormat FROM DefaultReverseHostFormats WHERE IsDefault = 1";

                DataReaderWrapper(sql,
                    reader =>
                    {
                        result.Add(reader.GetString("HostFormat"));
                    });
            }

            return result.ToArray();
        }


        public string GetDomainID(string domain) {
            string result = null;

            var sql = "SELECT domain_id FROM domains WHERE domain = ?domain";
            DataReaderWrapper(sql,
                new List<MySqlParameter>
                {
                    new MySqlParameter("?domain", MySqlDbType.VarChar){ Value = domain }
                },
                reader => {
                    result = reader.GetString("domain_id");
                });

            return result;
        }




        public ReverseDns GetReverseDns(string domain, string ipAddress)
        {
            ReverseDns result = null;

            var sql = "SELECT domain_id, domain, status FROM domains WHERE domain = ?domain";

            DataReaderWrapper(sql,
                new List<MySqlParameter>
				{
					new MySqlParameter("?domain", MySqlDbType.VarChar){ Value = domain }
				},
                reader =>
                {
                    result = new ReverseDns();
                    result.DomainId = reader.GetInt32("domain_id");
                    result.Domain = reader.GetString("domain");
                    result.Status = EnumParser.ParseDomainStatuses(reader.GetString("status"));
                    result.IPAddress = ipAddress;
                });

            if (result != null)
            {
                var hosts = new List<string>();

                sql = "SELECT host FROM records WHERE domain_id = ?domainId AND type = \'H\' AND val = ?ipAddress";

                DataReaderWrapper(sql,
                    new List<MySqlParameter>
				    {
					    new MySqlParameter("?domainId", MySqlDbType.Int32){ Value = result.DomainId },
                        new MySqlParameter("?ipAddress", MySqlDbType.VarChar){ Value = ipAddress }
				    },
                    reader =>
                    {
                        hosts.Add(reader.GetString("host"));
                    });

                result.HostNames = hosts.ToArray();
            }

            return result;
        }

        public int? GetDomainIdByDomain(string domain)
        {
            int? domainId = null;

            var sql = "SELECT domain_id FROM domains WHERE domain = ?domain AND status != \'D\'"; //IN (\'A\', \'E\', \'M\', \'R\', \'S\', \'U\')";
            DataReaderWrapper(sql,
                new List<MySqlParameter>
				    {
					    new MySqlParameter("?domain", MySqlDbType.VarChar){ Value = domain }
				    },
                reader =>
                {
                    domainId = reader.GetInt32("domain_id");
                });

            return domainId;
        }

        public void SetReverseDns(int domainId, string ipAddress, string[] hostNames)
        {

            var sql = "DELETE FROM records WHERE domain_id = ?domainId AND type = \'H\' AND val = ?ipAddress";
            ExecuteSqlWrapper(sql,
                new List<MySqlParameter>
				{
					new MySqlParameter("?domainId", MySqlDbType.Int32){ Value = domainId },
                    new MySqlParameter("?ipAddress", MySqlDbType.VarChar){ Value = ipAddress }
				});


            foreach (var host in hostNames)
            {
                sql = "INSERT INTO records (domain_id, host, type, val) VALUES (?domainId, ?host, \'H\', ?ipAddress)";
                ExecuteSqlWrapper(sql,
                    new List<MySqlParameter>
				    {
					    new MySqlParameter("?domainId", MySqlDbType.Int32){ Value = domainId },
                        new MySqlParameter("?host", MySqlDbType.VarChar){ Value = host },
                        new MySqlParameter("?ipAddress", MySqlDbType.VarChar){ Value = ipAddress }
				    });
            }


            sql = "UPDATE domains SET status = \'M\', mod_from = \'O\' WHERE domain_id = ?domainId";
            ExecuteSqlWrapper(sql,
                new List<MySqlParameter>
				{
					new MySqlParameter("?domainId", MySqlDbType.Int32){ Value = domainId }
				});
        }
    }
}