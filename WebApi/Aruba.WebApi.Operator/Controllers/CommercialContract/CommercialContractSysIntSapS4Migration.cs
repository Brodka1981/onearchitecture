using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Configuration;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class CommercialContractSysIntSapS4Migration
    {
        public class MappingMySqlDalBase //: MappingDalBase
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

            public void OpenConnection(ref MySqlConnection connection)
            {
                if (connection.State != System.Data.ConnectionState.Open)
                {
                    //connection.OpenAsync();
                    connection.Open();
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
            public List<ReadModel.CommContractsSAPMaterialMappings> GetSAPMaterialMappings(int par_ArticoloPacchetto, List<int> IdArticoliPacchetto, List<int> IdArticoliExtra, List<int> idArticoliSconto, bool isDiscountService,bool isCloudService)
            {
                List<ReadModel.CommContractsSAPMaterialMappings> result = new List<ReadModel.CommContractsSAPMaterialMappings>();
                if (isCloudService)
                {
                    connessione = new MySqlConnection(ConnectionString);
                    string companyCode = ConfigurationManager.AppSettings["SAPMaterial_CompanyCode"];
                    string destination = ConfigurationManager.AppSettings["SAPMaterial_CloudDestination"];
                    string salesChannel = ConfigurationManager.AppSettings["SAPMaterial_SalesChannel"];
                    string orderArticleId = ConfigurationManager.AppSettings["SAPMaterial_CloudOrderArticleId"];
                    int cloudArticleId = ConfigurationManager.AppSettings["SAPMaterial_CloudArticleId"].ToInt(0);
                 
                    var sqlMapping = String.Format(//"SELECT `_id` as tabId, mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    "SELECT mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    " FROM material_mappings " +
                    " WHERE company_code = ?companyCode" +
                    "   AND destination = ?destination" +
                    "   AND sales_channel = ?salesChannel" +
                    "   AND order_article_id in ({0})" +
                    "   AND(package_id IS NULL OR package_id = \'\')" +
                    "   AND item_article_id in ({1});", orderArticleId, cloudArticleId);
                    
                    var parameters = new List<MySqlParameter>
                    {
                        new MySqlParameter("?companyCode", MySqlDbType.VarChar){ Value = companyCode },
                        new MySqlParameter("?destination", MySqlDbType.VarChar){ Value = destination },
                        new MySqlParameter("?salesChannel", MySqlDbType.VarChar){ Value = salesChannel },
                    };
                    try
                    {
                        // Apertura connessione
                        OpenConnection(ref connessione);

                        using (MySqlCommand cmd = new MySqlCommand(sqlMapping, connessione))
                        {
                            foreach (var param in parameters)
                                cmd.Parameters.Add(param);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    while (reader.Read())
                                    {
                                        var singleRow = new ReadModel.CommContractsSAPMaterialMappings();

                                        //singleRow.tabId = reader.GetUInt64("tabId").ToString();
                                        singleRow.mapping_id = reader.GetInt64("mapping_id");
                                        singleRow.package_id = reader.GetString("package_id");
                                        singleRow.order_article_id = reader.GetString("order_article_id");
                                        singleRow.item_article_id = reader.GetString("item_article_id");
                                        singleRow.osa_id = reader.GetString("osa_id");
                                        singleRow.item_id = reader.GetString("item_id");
                                        singleRow.legacy_item_version = reader.GetString("legacy_item_version");
                                        singleRow.sap_material_no = reader.GetString("sap_material_no");
                                        singleRow.sap_characteristics = !reader.IsDBNull(reader.GetOrdinal("sap_characteristics")) ? reader.GetString("sap_characteristics") : string.Empty;
                                        /* per il cloud tutti gli articoli sono mappati in uno solo predefinito */
                                        result.Add(singleRow);
                                    }
                                }
                            }
                        }

                        // Chiusura connessione
                        if (!CloseConnection(ref connessione)) //Errore nella chiusura della connessione.
                            throw new Exception(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_CLOSE_CONNECTION_FAILED.Message);

                    }
                    catch (Exception ex)
                    {
                        CloseConnection(ref connessione);
                        throw new Exception(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_CONNECTION_FAILED.Message + ": " + ex.Message, ex);
                    }

                }
                else
                {
                    result = GetSAPMaterialMappings(par_ArticoloPacchetto, IdArticoliPacchetto, IdArticoliExtra, idArticoliSconto, isDiscountService);
                }

                return result;
            }
         
            public List<ReadModel.CommContractsSAPMaterialMappings> GetSAPMaterialMappings(int par_ArticoloPacchetto, List<int> IdArticoliPacchetto, List<int> IdArticoliExtra, List<int> idArticoliSconto,bool isDiscountService)
            {
                List<ReadModel.CommContractsSAPMaterialMappings> result = new List<ReadModel.CommContractsSAPMaterialMappings>();
                connessione = new MySqlConnection(ConnectionString);
                
                string companyCode = ConfigurationManager.AppSettings["SAPMaterial_CompanyCode"];
                string destination = ConfigurationManager.AppSettings["SAPMaterial_Destination"];
                string salesChannel = ConfigurationManager.AppSettings["SAPMaterial_SalesChannel"];
                string orderArticleId = ConfigurationManager.AppSettings["SAPMaterial_OrderArticleId"];
                int discountService = ConfigurationManager.AppSettings["SAPMaterial_DiscountService"].ToInt(0);
                int discountItem = ConfigurationManager.AppSettings["SAPMaterial_DiscountItem"].ToInt(0);
                int articoloPacchetto = isDiscountService ? discountService : par_ArticoloPacchetto;
                List<int> idArticoliExtraOrDiscount = new List<int>();
                if(IdArticoliExtra.Count>0)
                    idArticoliExtraOrDiscount.AddRange(IdArticoliExtra);

                var queryService = //"SELECT `_id` as tabId, mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    "SELECT mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" + 
                    " FROM material_mappings " +
                    " WHERE company_code = ?companyCode" +
                    "   AND destination = ?destination" +
                    "   AND sales_channel = ?salesChannel" +
                    "   AND order_article_id in ({0})" +
                    "   AND package_id = ?packageId" +
                   "   AND((item_article_id IS NULL OR item_article_id = \'\')" +
                   "{1})";

                var queryDiscount = (idArticoliSconto.Count > 0 && !isDiscountService).Equals(false)? string.Empty : (" UNION "+
                    //"SELECT `_id` as tabId, mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    "SELECT mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    " FROM material_mappings " +
                    " WHERE company_code = ?companyCode" +
                    "   AND destination = ?destination" +
                    "   AND sales_channel = ?salesChannel" +
                    "   AND order_article_id in ({0})" +
                    "   AND package_id = " + discountService.ToString() +
                   "   AND((item_article_id IS NULL OR item_article_id = \'\'))");

                var queryBundle = IdArticoliPacchetto.Count<=0 ? string.Empty : 
                    string.Format("   OR item_article_id IN({0})", string.Join(",", IdArticoliPacchetto));

                var queryExtra = idArticoliExtraOrDiscount.Count<=0 ? string.Empty :
                    (" UNION " +
                    //"SELECT `_id` as tabId, mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    "SELECT mapping_id,package_id,order_article_id,item_article_id,osa_id,item_id,legacy_item_version,sap_material_no,`characteristics`as sap_characteristics" +
                    " FROM material_mappings " +
                    " WHERE company_code = ?companyCode" +
                    "   AND destination = ?destination" +
                    "   AND sales_channel = ?salesChannel" +
                    "   AND order_article_id in ({0})" +
                    "   AND(package_id IS NULL OR package_id = \'\' OR package_id = ?packageId)" +
                    "   AND item_article_id in ({2})");

                var sql = String.Format((queryService + queryDiscount + queryExtra+";"), orderArticleId, queryBundle, string.Join(",", idArticoliExtraOrDiscount));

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
                    OpenConnection(ref connessione);
                   
                   // sql = "SET NAMES 'utf8mb4'; " + sql;// + " SET NAMES DEFAULT;";
                    
                    using (MySqlCommand cmd = new MySqlCommand(sql, connessione))
                    {

                        //cmd.ExecuteNonQuery();
                        //cmd.CommandText = sql;
                        foreach (var param in parameters)
                            cmd.Parameters.Add(param);
                        
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var listOfRow = new List<ReadModel.CommContractsSAPMaterialMappings>();
                                    var singleRow = new ReadModel.CommContractsSAPMaterialMappings();
                                    
                                    //singleRow.tabId = reader.GetUInt64("tabId").ToString();
                                    singleRow.mapping_id = reader.GetInt64("mapping_id");
                                    singleRow.package_id = reader.GetString("package_id");
                                    singleRow.order_article_id = reader.GetString("order_article_id");
                                    singleRow.item_article_id = reader.GetString("item_article_id");
                                    singleRow.osa_id = reader.GetString("osa_id");
                                    singleRow.item_id = reader.GetString("item_id");
                                    singleRow.legacy_item_version = reader.GetString("legacy_item_version");
                                    singleRow.sap_material_no = reader.GetString("sap_material_no");
                                    singleRow.sap_characteristics = !reader.IsDBNull(reader.GetOrdinal("sap_characteristics"))? reader.GetString("sap_characteristics") : string.Empty;
                                    /* verificare se il service o l'item sono di tipo sconto e riconvertirli in fase di assegnazione */
                                    /*package_id service viene sostituito */
                                    /*item_article_id item  duplicato per tutti gli articoli di tipo sconto nell'array */
                                    if (isDiscountService && singleRow.package_id.Equals(discountService.ToString()))
                                    {
                                        singleRow.package_id = par_ArticoloPacchetto.ToString();
                                        listOfRow.Add(singleRow);

                                    }
                                    if (idArticoliSconto.Count > 0 && reader.GetString("package_id").Equals(discountService.ToString()))// singleRow.item_article_id.Equals(discountItem.ToString()))
                                    {

                                        //listOfRow.Add(singleRow);
                                        foreach (int idArticolo in idArticoliSconto)
                                        {
                                            listOfRow.Add(new ReadModel.CommContractsSAPMaterialMappings
                                            {
                                                //tabId = singleRow.tabId,
                                                mapping_id = singleRow.mapping_id,
                                                package_id = string.Empty,
                                                order_article_id = singleRow.order_article_id,
                                                item_article_id = idArticolo.ToString(),
                                                osa_id = singleRow.osa_id,
                                                item_id = singleRow.item_id,
                                                legacy_item_version = singleRow.legacy_item_version,
                                                sap_material_no = singleRow.sap_material_no,
                                                sap_characteristics= singleRow.sap_characteristics
                                            });
                                        }
                                    }
                                    if (listOfRow.Count > 0)
                                        result.AddRange(listOfRow);
                                    else if(!singleRow.item_article_id.Equals(discountItem.ToString()))
                                        result.Add(singleRow);
                                }
                            }
                        }
                    }

                    // Chiusura connessione
                    if (!CloseConnection(ref connessione)) //Errore nella chiusura della connessione.
                        throw new Exception(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_CLOSE_CONNECTION_FAILED.Message);

                }
                catch (Exception ex)
                {
                    CloseConnection(ref connessione);
                    throw new Exception(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_CONNECTION_FAILED.Message + ": " + ex.Message, ex);
                }

                return result;
            }
 
        }


    }
}
