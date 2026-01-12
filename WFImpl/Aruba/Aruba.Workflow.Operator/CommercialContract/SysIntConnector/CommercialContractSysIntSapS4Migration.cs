using Aruba.DAL.Common;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Operator
{
   public class CommercialContractSysIntSapS4Migration: Aruba.WebApi.Operator.Controllers.CommercialContract.CommercialContractSysIntSapS4Migration
    {
       /* public class MappingMySqlDalBase //: MappingDalBase
        {
            public string ConfigName { get; private set; }
            public string ConnectionString { get; private set; }
            public string ProviderName { get; private set; } 
            public MySqlConnection connessione = null;

            public MappingMySqlDalBase(){
                MappingDalBase("ArubaSysIntSapS4");
            }
            public void  MappingDalBase(string configName)
            {
                    ConfigName = configName;
                    var connectionStringSetting = ConfigurationManager.ConnectionStrings[configName];
                    if (connectionStringSetting == null)
                        throw new Exception(string.Format("Cannot find connection string: {0}", configName));

                    ConnectionString = connectionStringSetting.ConnectionString;
                    ProviderName = connectionStringSetting.ProviderName;
             }
           
            public bool OpenConnection(ref MySqlConnection connection)
            {
                try
                {
                    if (connection.State != System.Data.ConnectionState.Open)
                    {
                        connection.Open();
                    }
                    return true;
                }
                catch (Exception )
                {
                    return false;
                }
            }

            public static bool CloseConnection(ref MySqlConnection connection)
            {
                try
                {
                    if (connection.State != System.Data.ConnectionState.Closed)
                    {
                        connection.Close();
                        connection.Dispose();
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            public List<CommContractsSAPMaterialMappings> GetSAPMaterialMappings(int articoloPacchetto, List<int> IdArticoliPacchetto, List<int> IdArticoliExtra)
            {
                List<CommContractsSAPMaterialMappings> result = new List<CommContractsSAPMaterialMappings>();
                connessione = new MySqlConnection(ConnectionString);
                
                string companyCode = ConfigurationManager.AppSettings["SAPMaterial_CompanyCode"];
                string destination = ConfigurationManager.AppSettings["SAPMaterial_Destination"];
                string salesChannel = ConfigurationManager.AppSettings["SAPMaterial_SalesChannel"];
                string orderArticleId = ConfigurationManager.AppSettings["SAPMaterial_OrderArticleId"];
                var queryBundle = "SELECT `_id` as tabId, mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    " FROM material_mappings " +
                    " WHERE company_code = ?companyCode" +
                    "   AND destination = ?destination" +
                    "   AND sales_channel = ?salesChannel" +
                    "   AND order_article_id in ({0})" +
                    "   AND package_id = ?packageId" +
                   "   AND((item_article_id IS NULL OR item_article_id = \'\')" +
                   "   OR item_article_id IN({1}))";

                var queryExtra = IdArticoliExtra.Count<=0 ? string.Empty :
                    (" UNION " +
                    "SELECT `_id` as tabId, mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    " FROM material_mappings " +
                    " WHERE company_code = ?companyCode" +
                    "   AND destination = ?destination" +
                    "   AND sales_channel = ?salesChannel" +
                    "   AND order_article_id in ({0})" +
                    "   AND(package_id IS NULL OR package_id = \'\')" +
                    "   AND item_article_id in ({2})");

                var sql = String.Format((queryBundle + queryExtra+";"), orderArticleId, string.Join(",", IdArticoliPacchetto), string.Join(",", IdArticoliExtra));

                var parameters = new List<MySqlParameter>
                {
                    new MySqlParameter("?companyCode", MySqlDbType.VarChar){ Value = companyCode },
                    new MySqlParameter("?destination", MySqlDbType.VarChar){ Value = destination },
                    new MySqlParameter("?salesChannel", MySqlDbType.VarChar){ Value = salesChannel },
                    new MySqlParameter("?packageId", MySqlDbType.VarChar){ Value = articoloPacchetto }
                };

                try
                {
                    // Apertura connessione
                    if (!OpenConnection(ref connessione))
                        throw new Exception("Errore nell'apertura della connessione.");

                    using (MySqlCommand cmd = new MySqlCommand(sql, connessione))
                    {
                        foreach (var param in parameters)
                            cmd.Parameters.Add(param);
                       
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var singleRow = new CommContractsSAPMaterialMappings();
                                    singleRow.tabId = reader.GetString("tabId");
                                    singleRow.mapping_id = reader.GetInt64("mapping_id");
                                    singleRow.package_id = reader.GetString("package_id");
                                    singleRow.order_article_id = reader.GetString("order_article_id");
                                    singleRow.item_article_id = reader.GetString("item_article_id");
                                    singleRow.osa_id = reader.GetString("osa_id");
                                    singleRow.item_id = reader.GetString("item_id");
                                    singleRow.legacy_item_version = reader.GetString("legacy_item_version");
                                    singleRow.sap_material_no = reader.GetString("sap_material_no");
                                    singleRow.sap_characteristics = !reader.IsDBNull(reader.GetOrdinal("sap_characteristics"))? reader.GetString("sap_characteristics") : string.Empty;
                                    result.Add(singleRow);
                                }
                            }
                        }
                    }

                    // Chiusura connessione
                    if (!CloseConnection(ref connessione))
                        throw new Exception("Errore nella chiusura della connessione.");
                }
                catch (Exception ex)
                {
                    CloseConnection(ref connessione);
                    throw new Exception("Errore: " + ex.Message);
                }
                return result;
            }
 
        }

        */
    }
}
