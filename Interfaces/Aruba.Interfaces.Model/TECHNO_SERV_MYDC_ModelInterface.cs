using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel.SDN;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.SDN;
using ReadModels = Aruba.Interfaces.ReadModel;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using Aruba.Interfaces.Helpers;
using System.Reflection;
using System.Security.AccessControl;
using Aruba.Interfaces.Helpers.Classidra;
using Aruba.ServiceReferences.TechnorailSec;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel.CONNECTIVITY.Egon;

namespace Aruba.Interfaces.Model
{
    public partial class TECHNO_SERV_ModelInterface
    {
        #region SWAAS constant
        //SwaasInterfaceReadModel _swaas;
        private string keyCloakApiUrlBase = ConfigurationManager.AppSettings["SDN.KeyCloak.ApiBaseUrl"];
        private string keyCloakClientId = ConfigurationManager.AppSettings["SDN.KeyCloak.ClientId"];
        private string keyCloakClientSecret = ConfigurationManager.AppSettings["SDN.KeyCloak.ClientSecret"];
        private string SDNApiUrlBase = ConfigurationManager.AppSettings["SDN.ApiBaseUrl"];

        //private string keyCloakApiUrlBase = "https://login2.devops.aruba.it/auth/realms/aruba-int/protocol/openid-connect/token";
        //private string keyCloakClientId = "sdnmiddleware-client-03";
        //private string keyCloakClientSecret = "whbFCcuiRNgbz4YsHmt9rVniUy7CcjMR";
        //private string SDNApiUrlBase = "https://sdn.devops.aruba.it/";

        private const string SDN_REFERRER_CONTEXT = "server-dedicati";
        #endregion
        
        public void SetMyDatacenterModuleCustomName(MyDatacenterModuleType moduleType, int moduleId, string customName)
        {
            var sql = "";
            switch (moduleType)
            {
                case MyDatacenterModuleType.Server:
                    sql = "update ServerDedicati set NomeServerCustom = @CustomName where IDServerDedicato = @ModuleId";
                    break;
                case MyDatacenterModuleType.Switch:
                    sql = "update ServerDedicatiSwitch set NomeSwitchCustom = @CustomName where IdServerDedicatiSwitch = @ModuleId";
                    break;
                case MyDatacenterModuleType.Firewall:
                    sql = "update ServerDedicatiFirewall set NomeFirewallCustom = @CustomName where IdServerDedicatiFirewall = @ModuleId";
                    break;
                case MyDatacenterModuleType.CloudBackup:
                    sql = "update ServerDedicatiCloudBackup set NomeCloudBackupCustom = @CustomName where IdServerDedicatiCloudBackup = @ModuleId";
                    break;
                case MyDatacenterModuleType.BoxStorage:
                    sql = "update ServerDedicatiBoxStorage set NomeBoxStorageCustom = @CustomName where IdServerDedicatiBoxStorage = @ModuleId";
                    break;
                case MyDatacenterModuleType.Project:
                    sql = "update MyDatacenterProjects set MyDatacenterProjectName = @CustomName where MyDatacenterProjectId = @ModuleId";
                    break;
                default:
                    return;
            }

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@CustomName",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)customName ?? DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@ModuleId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)moduleId ?? SqlInt32.Null
                }
            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());

            //dal.ArubaTechnorailContext.USP_MyDatacenter_SetModuleCustomName(moduleId, (int)moduleType, customName);
        }

        public void SetMyDatacenterModuleLinkedServers(int moduleServerId, MyDatacenterModuleType moduleType, int moduleId, bool active)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetModuleLinkedServers(moduleServerId, (int)moduleType, moduleId,active);
        }

        /// <summary>
        /// Check if a user have bought a server from old chart and convert it to new chart.
        /// </summary>
        /// <param name="serverID">The ID of the server</param>
        /// <param name="paymentID">The MYDC migration paymentID</param>
        public bool MyDatacenterCheckMigration(int serverID, int paymentID)
        {
            bool result = false;
            var migrationDone = new ObjectParameter("MigrationDone", typeof(int));

            dal.ArubaTechnorailContext.USP_MyDatacenter_MigrateServer(serverID, paymentID, migrationDone);

            result = migrationDone.Value.ToBool();
            return result;
        }

        public bool UpdateServicesWithCloudDcsUsername(int idLogin, string cloudUsername)
        {
            bool result = false;

            //TODO: Mod SP: Segnare utenti che non hanno ARU su tabella e autorinnovo attivo. Se sono di tipo reseller, disabilitare autorinnovo su quei servizi.
            var dbResult = dal.ArubaTechnorailContext.USP_MyDatacenter_UpdateServicesCloudDcsUsername(cloudUsername, idLogin); //returning services with autorenew

            result = true;
            return result;
        }

        public void SetCustomPriceListConfigurationCodeToMyDatacenterService(int serviceId, string customPriceListConfigurationCode, MyDatacenterModuleType moduleType)
        {
            string sql;
            switch (moduleType)
            {
                case MyDatacenterModuleType.Server:
                    sql = "update ServerDedicati set CustomPriceListConfigurationCode = @customPriceListConfigurationCode where IDServerDedicato = @serviceId";
                    break;
                case MyDatacenterModuleType.Switch:
                    sql = "update ServerDedicatiSwitch set CustomPriceListConfigurationCode = @customPriceListConfigurationCode where IdServerDedicatiSwitch = @serviceId";
                    break;
                case MyDatacenterModuleType.Firewall:
                    sql = "update ServerDedicatiFirewall set CustomPriceListConfigurationCode = @customPriceListConfigurationCode where IdServerDedicatiFirewall = @serviceId";
                    break;
                case MyDatacenterModuleType.CloudBackup:
                    sql = "update ServerDedicatiCloudBackup set CustomPriceListConfigurationCode = @customPriceListConfigurationCode where IdServerDedicatiCloudBackup = @serviceId";
                    break;
                case MyDatacenterModuleType.BoxStorage:
                    sql = "update ServerDedicatiBoxStorage set CustomPriceListConfigurationCode = @customPriceListConfigurationCode where IdServerDedicatiBoxStorage = @serviceId";
                    break;
                default:
                    throw new ArgumentException($"Cannot set custom pricelist code for service {serviceId}. Wrong moduleType argument: {moduleType}.");
            }

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@customPriceListConfigurationCode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)customPriceListConfigurationCode ?? DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@serviceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlInt32.Null
                }
            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());

        }

        #region Modules insert

        public int InsertNewMyDatacenterSwitch(int articleId, string name, string customName, int idLogin)
        {
            var ret = new ObjectParameter("return", typeof(int));
            dal.ArubaTechnorailContext.USP_MyDatacenter_InsertNewSwitch(articleId,name,customName, idLogin,ret);
            return ret.Value.ToInt();
        }

        public int InsertNewMyDatacenterSwitchSWAAS(int serviceId, string cloudUsername, string itemName, int? maxAvailability = null)
        {
            var ret = new ObjectParameter("return", typeof(int));
            var swaasUsername = $"{cloudUsername}_{itemName}";
            dal.ArubaTechnorailContext.USP_MyDatacenter_InsertNewSwitchSWAAS(serviceId, swaasUsername, maxAvailability, ret);
            return ret.Value.ToInt();
        }

        public int InsertNewMyDatacenterFirewall(int articleId, string name, string customName, int idLogin, string modeSetting)
        {            
            var ret = new ObjectParameter("return", typeof(int));
            dal.ArubaTechnorailContext.USP_MyDatacenter_InsertNewFirewall(articleId, name, customName, idLogin, modeSetting, ret);
            return ret.Value.ToInt();
        }

        public int InsertNewMyDatacenterCloudBackup(int articleId, string name, string customName, int idLogin)
        {            
            var ret = new ObjectParameter("return", typeof(int));
            dal.ArubaTechnorailContext.USP_MyDatacenter_InsertNewCloudBackup(articleId, name, customName, idLogin, ret);
            return ret.Value.ToInt();
        }

        public int InsertNewMyDatacenterBoxStorage(int articleId, string name, string customName, int idLogin, string url)
        {
            var ret = new ObjectParameter("return", typeof(int));
            dal.ArubaTechnorailContext.USP_MyDatacenter_InsertNewBoxStorage(articleId, name, customName, idLogin, url, ret);
            return ret.Value.ToInt();
        }

        public TransationResult InsertNewMyDatacenterServer(string serverPassword, string serverName, int? iDLogin, int? iDLoginTemp, int? iDAnagInt, int? iDArtBandwidth, int? iDArtSo, bool? purchasedServer, int? serviceArticleId,
                                                                int? hddSoInstallArticleId, string hddSoInstallArticleDesc)
        {            
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciServerDedicato(serverPassword, serverName, iDLogin, iDLoginTemp, iDAnagInt, iDArtBandwidth, iDArtSo, purchasedServer, serviceArticleId, hddSoInstallArticleId, hddSoInstallArticleDesc,
                returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertNewMyDatacenterHousing(string serverName, int? iDLogin, int? customerID, int? bandaAttuale,  int? iDArtBanda)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            
            dal.ArubaTechnorailContext.USP_InserisciHousing(iDLogin, serverName, bandaAttuale, customerID, iDArtBanda, returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        #endregion

        #region Project management

        public int InsertNewMyDatacenterProject(int idLogin, string name, string bundleCode, List<MyDatacenterModuleIdentifier> moduleList)
        {
            List<string> stringsToJoin = new List<string>();

            //converting modules to string values. The pattern will be a comma-separated values of [moduleId]-[moduleTypeId]
            moduleList.ForEach(x => {
                var stringToAdd = string.Format("{0}-{1}", x.ModuleId, (int)x.ModuleType);
                stringsToJoin.Add(stringToAdd);
            });

            string strModules = String.Join(",", stringsToJoin.ToArray());

            #region query

            string query = @"DECLARE @myDatacenterProjectId int,
                            @moduleId int,
                            @moduleTypeId int,
                            @splittedValue nvarchar(100),
			                @myDatacenterModule_check int = NULL;

                            DECLARE @splittedValues table(
                                item nvarchar(100),
                                evaluated bit
                            );

                            DECLARE @currentValues table(
                                id int IDENTITY(1, 1),
                                item nvarchar(100)
                            );

                            DECLARE @BundleId int;

                            SELECT @BundleId = MyDatacenterProjectBundleId FROM [dbo].[MyDatacenterProjectBundles] WHERE [MyDatacenterProjectBundleCode] = @BundleCode

                            --Creating main line in MyDactacenter table:
	                INSERT INTO[dbo].[MyDatacenterProjects] ([MyDatacenterProjectName], [MyDatacenterProjectCustomName], [MyDatacenterProjectBundleId], [IdLogin], [CreationDate])

                         VALUES(@Name, @Name, @BundleId, @IdLogin, GETDATE());

                            SET @myDatacenterProjectId = SCOPE_IDENTITY()

                            --Generating MyDatacenterProjectModules from @modules string variable:
                            INSERT INTO @splittedValues
                            SELECT Item,0 FROM fn_SplitString2(@modules,',');

                            --looping through modules


                    WHILE((SELECT COUNT(*) FROM @splittedValues WHERE evaluated = 0) > 0) BEGIN
                        DELETE FROM @currentValues;
                            SET @myDatacenterModule_check = NULL;

                            --Getting one set of values

                        SELECT TOP 1 @splittedValue = item FROM @splittedValues WHERE evaluated = 0

                        -- Splitting values to obtain moduleId and moduleTypeID
                        INSERT INTO @currentValues(item)

                        SELECT Item FROM fn_SplitString2(@splittedValue,'-');

                            IF((SELECT COUNT(*) FROM @currentValues) = 2) BEGIN
                                SELECT TOP 1 @moduleId = CONVERT(int, item) FROM @currentValues ORDER BY id;
                            SELECT @moduleTypeId = CONVERT(int, item) FROM @currentValues ORDER BY id OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY;

                            --checking if the value is from the correct customer:
			                IF(@moduleTypeId = 1) BEGIN
                                SELECT @myDatacenterModule_check = IDServerDedicato FROM ServerDedicati WHERE IdLogin = @IdLogin AND IDServerDedicato = @moduleId

                            END ELSE IF(@moduleTypeId = 2) BEGIN
                               SELECT @myDatacenterModule_check = IdServerDedicatiSwitch FROM ServerDedicatiSwitch WHERE IdLogin = @IdLogin AND IdServerDedicatiSwitch = @moduleId

                            END ELSE IF(@moduleTypeId = 3) BEGIN
                               SELECT @myDatacenterModule_check = IdServerDedicatiFirewall FROM ServerDedicatiFirewall WHERE IdLogin = @IdLogin AND IdServerDedicatiFirewall = @moduleId

                            END ELSE IF(@moduleTypeId = 4) BEGIN
                               SELECT @myDatacenterModule_check = IdServerDedicatiCloudBackup FROM ServerDedicatiCloudBackup WHERE IdLogin = @IdLogin AND IdServerDedicatiCloudBackup = @moduleId

                            END ELSE IF(@moduleTypeId = 5) BEGIN
                               SELECT @myDatacenterModule_check = IdServerDedicatiBoxStorage FROM ServerDedicatiBoxStorage WHERE IdLogin = @IdLogin AND IdServerDedicatiBoxStorage = @moduleId

                            END


                            IF(@myDatacenterModule_check IS NULL) BEGIN

                                RAISERROR('Datacenter module doesnt''t exist or the specified loginID is not his owner', 18, -1)

                            END

                        END ELSE BEGIN

                            RAISERROR('Wrong module parameters', 18, -1)

                        END

                        INSERT INTO[dbo].[MyDatacenterProjectModules]([MyDatacenterProjectId],[ModuleServiceTypeId],[ModuleId])
			                 VALUES(@myDatacenterProjectId, @moduleTypeId, @moduleId);

                            --Updating memory table row for WHILE check!
                           UPDATE @splittedValues SET evaluated = 1 WHERE item = @splittedValue
   

                       END
   
                       SET @Return = @myDatacenterProjectId;
            ";

            #endregion

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@Name",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = 50,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = name
                },
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)idLogin ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@modules",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = strModules
                },                
                new SqlParameter()
                {
                    ParameterName = "@BundleCode",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = 50,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = bundleCode
                },
                new SqlParameter()
                {
                    ParameterName = "@Return",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = null
                }

            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(query, parameters.ToArray());
            var resultParam = parameters.FirstOrDefault(p => p.ParameterName == "@Return");

            return resultParam.Value.ToInt();
        }

        public bool UpdateMyDatacenterProject(int loginId, int projectId, string name, List<MyDatacenterModuleIdentifier> moduleList)
        {
            List<string> stringsToJoin = new List<string>();

            moduleList.ForEach(x => {
                var stringToAdd = string.Format("{0}-{1}", x.ModuleId, (int)x.ModuleType);
                stringsToJoin.Add(stringToAdd);
            });

            string strModules = String.Join(",", stringsToJoin.ToArray());

            //dal.ArubaTechnorailContext.USP_MyDatacenter_UpdateProject(loginId, projectId, name, strModules, ret);

            #region query

            string query = @"	SET @Return = 0;

	                            DECLARE @moduleId int, 
			                            @moduleTypeId int,
			                            @splittedValue nvarchar(100),
			                            @foundModules int,	--temporary saving the count of found modules (to check if it's already inserted)
			                            @myDatacenterProjectId_check int = NULL,
			                            @myDatacenterModule_check int = NULL
	
	                            DECLARE @splittedValues table(
		                            item nvarchar(100),
		                            evaluated bit
	                            );

	                            DECLARE @currentValues table(
		                            id int IDENTITY(1,1),
		                            item nvarchar(100)
	                            );

	                            DECLARE @allModules table(
		                            moduleID int,
		                            moduleType int
	                            );
	                            -- Check if is a project of requesting user:
	                            SELECT @myDatacenterProjectId_check = [MyDatacenterProjectId] FROM MyDatacenterProjects
		                            WHERE IdLogin = @IdLogin AND [MyDatacenterProjectId] = @MyDatacenterId

	                            IF (@myDatacenterProjectId_check IS NULL) BEGIN
		                            RAISERROR('Datacenter doesnt''t exist or the specified loginID is not his owner', 18, -1)
	                            END

	                            --Updating main line in MyDactacenter table:
	                            UPDATE [dbo].[MyDatacenterProjects]
	                            SET [MyDatacenterProjectName] = @Name,
		                            [MyDatacenterProjectCustomName] = @Name
	                            WHERE [MyDatacenterProjectId] = @MyDatacenterId;

	                            --Generating MyDatacenterProjectModules from @modules string variable:
	                            INSERT INTO @splittedValues
	                            SELECT Item,0 FROM fn_SplitString2(@modules,',');
	
	                            --looping through modules
	                            WHILE((SELECT COUNT(*) FROM @splittedValues WHERE evaluated = 0) > 0) BEGIN
		                            DELETE FROM @currentValues;
		                            SET @myDatacenterModule_check = NULL;

		                            -- Getting one set of values
		                            SELECT TOP 1 @splittedValue = item FROM @splittedValues WHERE evaluated = 0

		                            -- Splitting values to obtain moduleId and moduleTypeID
		                            INSERT INTO @currentValues(item)
		                            SELECT Item FROM fn_SplitString2(@splittedValue,'-');

		                            IF((SELECT COUNT(*) FROM @currentValues) = 2) BEGIN
			                            SET @foundModules = 0;
			                            SELECT TOP 1 @moduleId = CONVERT(int,item) FROM @currentValues ORDER BY id;
			                            SELECT @moduleTypeId = CONVERT(int,item) FROM @currentValues ORDER BY id OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY;

			                            --checking if the value is from the correct customer:
			                            IF(@moduleTypeId = 1) BEGIN
				                            SELECT @myDatacenterModule_check = IDServerDedicato FROM ServerDedicati WHERE IdLogin = @IdLogin AND IDServerDedicato = @moduleId
			                            END ELSE IF (@moduleTypeId = 2) BEGIN
				                            SELECT @myDatacenterModule_check = IdServerDedicatiSwitch FROM ServerDedicatiSwitch WHERE IdLogin = @IdLogin AND IdServerDedicatiSwitch = @moduleId
			                            END ELSE IF (@moduleTypeId = 3) BEGIN
				                            SELECT @myDatacenterModule_check = IdServerDedicatiFirewall FROM ServerDedicatiFirewall WHERE IdLogin = @IdLogin AND IdServerDedicatiFirewall = @moduleId
			                            END ELSE IF (@moduleTypeId = 4) BEGIN
				                            SELECT @myDatacenterModule_check = IdServerDedicatiCloudBackup FROM ServerDedicatiCloudBackup WHERE IdLogin = @IdLogin AND IdServerDedicatiCloudBackup = @moduleId
			                            END ELSE IF (@moduleTypeId = 5) BEGIN
				                            SELECT @myDatacenterModule_check = IdServerDedicatiBoxStorage FROM ServerDedicatiBoxStorage WHERE IdLogin = @IdLogin AND IdServerDedicatiBoxStorage = @moduleId
			                            END 

			                            IF (@myDatacenterModule_check IS NULL) BEGIN
				                            RAISERROR('Datacenter module doesnt''t exist or the specified loginID is not his owner', 18, -1)
			                            END

			                            INSERT INTO @allModules(moduleId,moduleType) VALUES (@moduleId, @moduleTypeId)

			                            --checking if the module already exists:
			                            SELECT @foundModules = COUNT(*) FROM [dbo].[MyDatacenterProjectModules] M
			                            WHERE M.[MyDatacenterProjectId] = @MyDatacenterId
				                            AND M.[ModuleServiceTypeId] = @moduleTypeId
				                            AND M.[ModuleId] = @moduleId

			                            IF(@foundModules = 0) BEGIN
				                            -- Module doesn't exist: inserting
				                            INSERT INTO [dbo].[MyDataCenterProjectModules] ([MyDatacenterProjectId],[ModuleServiceTypeId],[ModuleId])
					                             VALUES (@MyDatacenterId, @moduleTypeId, @moduleId);
			                            END
		                            END ELSE BEGIN
			                            RAISERROR('Wrong module parameters', 18, -1)
		                            END 

		                            -- Updating memory table row for WHILE check!
		                            UPDATE @splittedValues SET evaluated = 1 WHERE item = @splittedValue

	                            END

	                            SET @Return = 1;";

            #endregion

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)loginId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@MyDatacenterId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)projectId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@Name",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = 50,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = name
                },
                new SqlParameter()
                {
                    ParameterName = "@modules",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = strModules
                },
                new SqlParameter()
                {
                    ParameterName = "@Return",
                    SqlDbType = System.Data.SqlDbType.Bit,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = null
                }

            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(query, parameters.ToArray());
            var resultParam = parameters.FirstOrDefault(p => p.ParameterName == "@Return");

            return resultParam.Value.ToBool();
        }

        public bool DeleteMyDatacenterProject(int loginId, int projectId)
        {
            var ret = new ObjectParameter("return", typeof(bool));

            dal.ArubaTechnorailContext.USP_MyDatacenter_DeleteProject(loginId, projectId, ret);

            return ret.Value.ToBool();
        }

        public bool DeleteMyDatacenterProjectModule(int loginId, int projectId, int moduleId, int moduleTypeId)
        {
            #region query
            var sql = @"DECLARE 
		                    @myDatacenterProjectId_check int = NULL,
		                    @myDatacenterModule_check int = NULL;	                    

	                    -- Check if is a project of requesting user:
	                    SELECT @myDatacenterProjectId_check = [MyDatacenterProjectId] FROM MyDatacenterProjects
		                    WHERE IdLogin = @IdLogin AND [MyDatacenterProjectId] = @MyDatacenterProjectId

	                    IF (@myDatacenterProjectId_check IS NULL) BEGIN
		                    RAISERROR('Datacenter doesnt''t exist or the specified loginID is not his owner', 18, -1)
	                    END

	                    --checking if the value is from the correct customer:
	                    IF(@ModuleServiceTypeId = 1) BEGIN
		                    SELECT @myDatacenterModule_check = IDServerDedicato FROM ServerDedicati WHERE IdLogin = @IdLogin AND IDServerDedicato = @moduleId
	                    END ELSE IF (@ModuleServiceTypeId = 2) BEGIN
		                    SELECT @myDatacenterModule_check = IdServerDedicatiSwitch FROM ServerDedicatiSwitch WHERE IdLogin = @IdLogin AND IdServerDedicatiSwitch = @moduleId
	                    END ELSE IF (@ModuleServiceTypeId = 3) BEGIN
		                    SELECT @myDatacenterModule_check = IdServerDedicatiFirewall FROM ServerDedicatiFirewall WHERE IdLogin = @IdLogin AND IdServerDedicatiFirewall = @moduleId
	                    END ELSE IF (@ModuleServiceTypeId = 4) BEGIN
		                    SELECT @myDatacenterModule_check = IdServerDedicatiCloudBackup FROM ServerDedicatiCloudBackup WHERE IdLogin = @IdLogin AND IdServerDedicatiCloudBackup = @moduleId
	                    END ELSE IF (@ModuleServiceTypeId = 5) BEGIN
		                    SELECT @myDatacenterModule_check = IdServerDedicatiBoxStorage FROM ServerDedicatiBoxStorage WHERE IdLogin = @IdLogin AND IdServerDedicatiBoxStorage = @moduleId
	                    END 

	                    IF (@myDatacenterModule_check IS NULL) BEGIN
		                    RAISERROR('Datacenter module doesnt''t exist or the specified loginID is not his owner', 18, -1)
	                    END

	                    -- Cancellazione del modulo
	                    DELETE FROM MyDatacenterProjectModules 
	                    WHERE [MyDatacenterProjectId] = @MyDatacenterProjectId 
		                    AND [ModuleServiceTypeId] = @ModuleServiceTypeId 
		                    AND [ModuleId] = @ModuleId;";
            #endregion

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)loginId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@MyDatacenterProjectId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)projectId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@ModuleId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)moduleId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@ModuleServiceTypeId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)moduleTypeId ?? SqlInt32.Null
                }
            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());

            return true;

            //var ret = new ObjectParameter("return", typeof(bool));

            //dal.ArubaTechnorailContext.USP_MyDatacenter_DeleteProjectModule(loginId, projectId, moduleId, moduleTypeId, ret);

            //return ret.Value.ToBool();
        }

        #endregion

        #region CloudBackup provisioning

        public void SetPendingMyDatacenterCloudBackupProvisionings(int PendingDcServiceCloudBackupProvisioningId, bool processed, DateTime? executionDate, string error)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetCloudBackupProvisioning(PendingDcServiceCloudBackupProvisioningId, processed, executionDate, error);
        }

        public void SetMyDatacenterCloudBackup(int dedicatedServerId, DateTime activationDate, DateTime expiringDate, int? cloudBackupArticleId, int? cloudBackupAccountId, string cloudBackupUsername, string cloudBackupUrl, bool? active = false)
        {

            dal.ArubaTechnorailContext.USP_MyDatacenter_SetCloudBackup(dedicatedServerId, cloudBackupArticleId, cloudBackupAccountId, cloudBackupUsername, activationDate, expiringDate, cloudBackupUrl,  active);
        }

        public void DeleteMyDatacenterCloudBackup(int dedicatedServerId, int cloudBackupArticleId)
        {

            dal.ArubaTechnorailContext.USP_MyDatacenter_DeleteCloudBackup(dedicatedServerId, cloudBackupArticleId);
        }

        #endregion

        #region AutoRenew

        public void SetAutoRenewFrequencyDurationMyDatacenter(MyDatacenterModuleType moduleType, int moduleId, int? frequencyDuration)
        {
            var sql = "";
            switch (moduleType)
            {
                case MyDatacenterModuleType.Server:
                    sql = "update ServerDedicati set FrequenzaAutoRinnovo = @FrequencyDuration where IDServerDedicato = @ModuleId";
                    break;
                case MyDatacenterModuleType.Switch:
                    sql = "update ServerDedicatiSwitch set FrequenzaAutoRinnovo = @FrequencyDuration where IDServerDedicatiSwitch = @ModuleId";
                    break;
                case MyDatacenterModuleType.Firewall:
                    sql = "update ServerDedicatiFirewall set FrequenzaAutoRinnovo = @FrequencyDuration where IDServerDedicatiFirewall = @ModuleId";
                    break;
                case MyDatacenterModuleType.CloudBackup:
                    sql = "update ServerDedicatiCloudBackup set FrequenzaAutoRinnovo = @FrequencyDuration where IdServerDedicatiCloudBackup = @ModuleId";
                    break;
                case MyDatacenterModuleType.BoxStorage:
                    sql = "update ServerDedicatiBoxStorage set FrequenzaAutoRinnovo = @FrequencyDuration where IdServerDedicatiBoxStorage = @ModuleId";
                    break;
                case MyDatacenterModuleType.Housing:
                    sql = "update Housing set FrequenzaAutoRinnovo = @FrequencyDuration where IDHousing = @ModuleId";
                    break;
                case MyDatacenterModuleType.Project:
                    sql = "update MyDatacenterProjects set FrequenzaAutoRinnovo = @FrequencyDuration where MyDatacenterProjectId = @ModuleId";
                    break;
                default:
                    return;
            }

            var parameters = new List<SqlParameter>()
            {                
                new SqlParameter()
                {
                    ParameterName = "@ModuleId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)moduleId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@FrequencyDuration",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)frequencyDuration ?? SqlInt32.Null
                }
            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());


            //dal.ArubaTechnorailContext.USP_MyDatacenter_SetAutoRenewFrequencyDuration(moduleType, serviceId, frequencyDuration);
        }

        public void SetMyDatacenterProjectAutoRenew(int projectID, bool enable, int? deviceID, DeviceType? deviceType)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetProjectAutoRenew(projectID, deviceID, (int?)deviceType, enable);
        }

        #endregion

        #region SWAAS

        #region SWAAS provisioning

        public void EnqueueMyDatacenterSWAASProvisioningRequest(int serviceId, int? itemId, SwitchSWAASProvisioningType ProvisioningType = SwitchSWAASProvisioningType.Activation, DateTime? executionDate = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_EnqueueSwitchSWAASProvisioningRequest(serviceId, itemId, (int)ProvisioningType, executionDate);
        }

        public void SetMyDatacenterSWAASProvisioningPendingRequest(int pendingSWAASProvisioningId, DateTime? executionDate, string note = null, string error = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetSWAASProvisioning(pendingSWAASProvisioningId, false, executionDate, note, error);
        }

        public void EvadeMyDatacenterSWAASProvisioningPendingRequest(int pendingSWAASProvisioningId, int? itemId = null, string note = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_EvadeSWAASProvisioningPendingRequest(pendingSWAASProvisioningId, itemId, note);
        }

        public void SetSWAAS(int serviceId, int maxAvailability, string userName = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetSwitchSWAAS(serviceId, maxAvailability, userName);
        }

        public void ActivateServerDedicatiSwitch(int serviceId, int? duration = null, bool? setAsConfiguredService = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_ActivateServerDedicatiSwitch(serviceId, duration, setAsConfiguredService);
        }

        public void UpdateServerDedicatiSwitch(int serviceId, int? articleId = null, int? duration = null, int? itemId = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_UpdateServerDedicatiSwitch(serviceId, articleId, duration, itemId);
        }

        public void SetServerDedicatiSwitchOffline(int serviceId)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetServerDedicatiSwitchOffline(serviceId);
        }

        public void SetServerDedicatiSwitchOnline(int serviceId)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetServerDedicatiSwitchOnline(serviceId);
        }

        public void DeleteServerDedicatiSwitch(int serviceId)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_DeleteServerDedicatiSwitch(serviceId);
        }

        #endregion SWAAS provisioning

        #region SWAAS virtualnetwork post

        public PostSwaasVirtualNetworkResponse PostSwaasVirtualnetwork(MyDatacenterSWAASPostSDNVirtualNetwork virtualnetwork, string swaasUsername)
        {
            var sdnResult = InitSDNInterface().PostVirtualNetwork(virtualnetwork.FriendlyName,virtualnetwork.Region, virtualnetwork.CallbackUrl, swaasUsername);
            var result = new PostSwaasVirtualNetworkResponse(sdnResult);

            return result;
        }

        public PutSwaasVirtualNetworkFriendlyNameResponse PutSwaasVirtualNetworkFriendlyName(string friendlyName, string virtualNetworkId, string swaasUsername)
        {
            var sdnResult = InitSDNInterface().PutVirtualNetworkFriendlyName(friendlyName,virtualNetworkId,swaasUsername);
            var result = new PutSwaasVirtualNetworkFriendlyNameResponse(sdnResult);

            return result;

        }

        public DeleteSwaasVirtualNetworkResponse DeleteSwaasVirtualNetwork(string virtualNetworkId, string swaasUsername)
        {
            var sdnResult = InitSDNInterface().DeleteVirtualNetwork(virtualNetworkId, swaasUsername);
            var result = new DeleteSwaasVirtualNetworkResponse(sdnResult);

            return result;

        }

        public PostSwaasVirtualNetworkResourceResponse PostSwaasVirtualnetworkResource(string virtualNetworkId, string swaasUsername, string pod, string resourceName, string resourceType, MyDatacenterSWAASSwitchInfo switchInfo)
        {
            Helpers.SDN.Models.SDNSWAASSwitchInfo sdnSwitchInfo = new Helpers.SDN.Models.SDNSWAASSwitchInfo(switchInfo.SwitchIP, switchInfo.SwitchName, switchInfo.SwitchPort, switchInfo.VirtualSwitchName, switchInfo.ServiceName);

            var sdnResult = InitSDNInterface().PostVirtualNetworkResource(virtualNetworkId, swaasUsername, pod, resourceName, resourceType, sdnSwitchInfo);
            var result = new PostSwaasVirtualNetworkResourceResponse(sdnResult);

            return result;

        }

        public DeleteSwaasVirtualNetworkResourceResponse DeleteSwaasVirtualNetworkResource(SDNDeleteResource virtualNetworkResource, string swaasUsername)
        {
            var resourceName_split = virtualNetworkResource.ResourceName.Split('_');
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);
            var switchInfo = readModel.GetServerDedicatoSwitchInfo(resourceName_split.Last(), virtualNetworkResource.IdSwitch,virtualNetworkResource.ResourceType );
            if ( string.IsNullOrEmpty(switchInfo.SwitchPort) || string.IsNullOrEmpty(switchInfo.SwitchName))
            {
                return new DeleteSwaasVirtualNetworkResourceResponse()
                {
                    OperationId = new SDNOperationResult() { OperationId = string.Empty },
                    Error = new SDNError()
                    {
                        //update with new code below
                        //Errors = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_SWITCHINFOEMPTY.AddPar(new string[] { serverName_split.Last() }).Code,
                        Errors = MessageCodesMyDatacenter.ERR_MYDC_SWAAS_DELETEVIRTUALNETWORKRESOURCE.AddPar(new string[] { virtualNetworkResource.ResourceName, virtualNetworkResource.IdVirtualNetwork, virtualNetworkResource.IdSwitch.ToString() }).Code,

                    }
                };
            }

            var virtualNetwork = InitSDNInterface().GetVirtualNetwork(virtualNetworkResource.IdVirtualNetwork,swaasUsername);
            switchInfo.VirtualSwitchName = virtualNetwork.Network.FriendlyName; //resourceName_split.First();
            switchInfo.ServiceName = resourceName_split.Last();

            Helpers.SDN.Models.SDNSWAASSwitchInfo sdnSwitchInfo = new Helpers.SDN.Models.SDNSWAASSwitchInfo(switchInfo.SwitchIP, switchInfo.SwitchName,switchInfo.SwitchPort, switchInfo.VirtualSwitchName, switchInfo.ServiceName);
            
            //check in the middle 
            var sdnResult = InitSDNInterface().DeleteVirtualNetworkResource(swaasUsername, virtualNetworkResource.IdVirtualNetwork, virtualNetworkResource.IdResource, sdnSwitchInfo);

            var result = new DeleteSwaasVirtualNetworkResourceResponse(sdnResult);
            return result;

        }

        public SetStatusSwaasVirtualNetworkResponse ReactivateSwaasVirtualNetwork(string idVirtualNetwork, string swaasUsername)
        {
            var sdnResult = InitSDNInterface().SetStatusVirtualNetwork(idVirtualNetwork,swaasUsername, Helpers.SDN.Models.Enums.SDNVirtualNetworkStatus.Active);
            var result = new SetStatusSwaasVirtualNetworkResponse(sdnResult);

            return result;

        }

        public SetStatusSwaasVirtualNetworkResponse SuspendSwaasVirtualNetwork(string idVirtualNetwork, string swaasUsername)
        {
            var sdnResult = InitSDNInterface().SetStatusVirtualNetwork(idVirtualNetwork, swaasUsername, Helpers.SDN.Models.Enums.SDNVirtualNetworkStatus.Suspended);

            var result = new SetStatusSwaasVirtualNetworkResponse(sdnResult);
            return result;
        }

        #endregion SWAAS virtualnetwork post

        #region SWAAS UTILITIES
        private SDNInterface InitSDNInterface()
        {


            if (string.IsNullOrEmpty(keyCloakApiUrlBase) ||
                    string.IsNullOrEmpty(keyCloakClientId) ||
                    string.IsNullOrEmpty(keyCloakClientSecret) ||
                    string.IsNullOrEmpty(SDNApiUrlBase))
            {
                throw new Exception(MessageCodesMyDatacenter.ERR_MYDC_SWAAS_MISSINGCONFIGURATION.Message);
            }
            var keycloak_access_token = new SDNWithKeyClockInterfaceReadModel(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret).GetToken();
            SDNInterface sdn = new SDNInterface(SDNApiUrlBase, keycloak_access_token, SDN_REFERRER_CONTEXT);
            return sdn;
        }

        #endregion

        #endregion SWAAS

        #region BoxStorage

        private ClassidraAPIBoxStorage classidraAPIBoxStorage = null;

        private ClassidraAPIBoxStorage GetClassidraAPIBoxStorageInstance()
        {
            return classidraAPIBoxStorage ?? new ClassidraAPIBoxStorage();
        }

        public bool SetBoxStorageSpianato(MyDatacenterBoxStorageSetServiceDisposedParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);
            
            //get info
            var boxStorageName = readModel.GetBoxStorageNameFromID(request.ServiceID);
            var boxStorageLogin = readModel.GetBoxStorageLogin(request.ServiceID);
            
            //call Classidra
            try
            {
                classidraAPIBoxStorage = GetClassidraAPIBoxStorageInstance();
                var apiResult = classidraAPIBoxStorage.RevokeSmartStorage(boxStorageName, boxStorageLogin);
            }
            catch
            {
                //do something
            }

            //delete from technorail
            result = SpianaBoxStorage(request.ServiceID);

            return result;
        }

        private bool SpianaBoxStorage(int serviceId)
        {
            var sql = "UPDATE ServerDedicatiBoxStorage SET "+
                " Attivo = 0 , "+
                " Spianato = 1 , " +
                " Staccato = 1 , " +
                " DataScadenza = @DataScadenza , " +
                " DataDisattivazione = @DataDisattivazione , " +
                " DataEliminazione = @DataEliminazione , " +
                " DataOffline = @DataOffline " +
                " WHERE IdServerDedicatiBoxStorage = @ModuleId ";

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@DataScadenza",
                    SqlDbType = System.Data.SqlDbType.DateTime,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)  DateTime.Now
                },
                new SqlParameter()
                {
                    ParameterName = "@DataDisattivazione",
                    SqlDbType = System.Data.SqlDbType.DateTime,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)  DateTime.Now
                },
                new SqlParameter()
                {
                    ParameterName = "@DataEliminazione",
                    SqlDbType = System.Data.SqlDbType.DateTime,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)  DateTime.Now
                },
                new SqlParameter()
                {
                    ParameterName = "@DataOffline",
                    SqlDbType = System.Data.SqlDbType.DateTime,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)  DateTime.Now
                },
                new SqlParameter()
                {
                    ParameterName = "@ModuleId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlInt32.Null
                }
            };
            try
            {
                var updateResult = dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());
                if(updateResult != 1)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;

        }

        public bool SetBoxStoragePassword(MyDatacenterBoxStorageSetPasswordParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);
            var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);


            var bsManager = InitBoxStorageManager(boxStorageName);
            bool apiResult = bsManager.SetPassword(request.Password).Result;
            if (apiResult)
            {
                dal.ArubaTechnorailContext.USP_MyDatacenter_SetServerDedicatiBoxStorageFirstSetupDone(true, request.IdBoxStorage);
                result = true;
            }

            return result;
        }

        public bool EnableBoxStorageService(MyDatacenterBoxStorageEnableServiceParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            result = bsManager.EnableService(request.ServiceType, request.Enable).Result;

            return result;
        }

        public bool CreateBoxStorageDataset(MyDatacenterBoxStorageCreateDatasetParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);
            //check maxdataset - currentdataset
            var currentDataSets = readModel.GetBoxStorageDatasets(request.IdBoxStorage);
            var maxDatasets = readModel.GetDedicatedServerBoxStorageDetails(request.IdBoxStorage).MaxDatasets;
            var maxSmartFolders = maxDatasets ?? 0;
            if (currentDataSets.Where(x => x.IsRootFolder).Count() < maxSmartFolders)
            {
                var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);
                var bsManager = InitBoxStorageManager(boxStorageName);

                //check for availableSpace:
                var rootFolder = currentDataSets.Where(x => x.IsRootFolder == true).FirstOrDefault();
                if(rootFolder != null && rootFolder.RawAvailableSpace == 0)
                {
                    //NO MORE SPACE AVAILABLE! simulating TrueNAS error:
                    var newEx = new Exception("error on remote machine", new BoxStorageInternalException(Helpers.BoxStorage.Models.ProxyResponseCode.VALIDATION_ERROR, "out of space"));
                    throw newEx;
                }

                result = bsManager.CreateDataset(request.DatasetName).Result;
            }
            return result;
        }

        public bool DeleteBoxStorageDataset(MyDatacenterBoxStorageDeleteDatasetParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            result = bsManager.DeleteDataset(request.DatasetId).Result;

            return result;
        }

        public bool CreateBoxStorageSnapshot(MyDatacenterBoxStorageCreateSnapshotParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            var boxStorageInfo = readModel.GetBoxStorageLimitsFromID(request.IdBoxStorage);
            var bsManager = InitBoxStorageManager(boxStorageInfo.Name);
            var snapshotsInfo = bsManager.GetBoxStorageSnapshotsInfo(boxStorageInfo.MaxSnapshots).Result;

            if (snapshotsInfo.AvailableSnapshots > 0)
            {
                //getting available space:
                var rootFolder = readModel.GetBoxStorageDatasets(request.IdBoxStorage).Where(x => x.IsRootFolder == true).FirstOrDefault();
                if (rootFolder != null && rootFolder.RawAvailableSpace == 0)
                {
                    //NO MORE SPACE AVAILABLE! simulating TrueNAS error:
                    var newEx = new Exception("error on remote machine", new BoxStorageInternalException(Helpers.BoxStorage.Models.ProxyResponseCode.VALIDATION_ERROR, "out of space"));
                    throw newEx;
                }

                result = bsManager.CreateManualSnapshot(request.DatasetName).Result;
            }
            else
            {
                throw new Exception($"Not enough snapshots available! Requested: 1 (manual) ; Available: {snapshotsInfo.AvailableSnapshots}");
            }

            return result;
        }

        public bool DeleteBoxStorageSnapshot(MyDatacenterBoxStorageDeleteSnapshotParameter request) 
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            result = bsManager.DeleteSnapshot(request.SnapshotId).Result;

            return result;
        }

        public bool RestoreBoxStorageSnapshot(MyDatacenterBoxStorageRestoreSnapshotParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);
            var bsManager = InitBoxStorageManager(boxStorageName);
            result = bsManager.RestoreSnapshot(request.SnapshotId).Result;

            return result;
        }

        public bool CreateBoxStorageSnapshotTask(MyDatacenterBoxStorageCreateSnapshotTaskParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            //getting available space:
            var rootFolder = readModel.GetBoxStorageDatasets(request.IdBoxStorage).Where(x => x.IsRootFolder == true).FirstOrDefault();
            if (rootFolder != null && rootFolder.RawAvailableSpace == 0)
            {
                //NO MORE SPACE AVAILABLE! simulating TrueNAS error:
                var newEx = new Exception("error on remote machine", new BoxStorageInternalException(Helpers.BoxStorage.Models.ProxyResponseCode.VALIDATION_ERROR, "out of space"));
                throw newEx;
            }

            var boxStorageInfo = readModel.GetBoxStorageLimitsFromID(request.IdBoxStorage);
            var bsManager = InitBoxStorageManager(boxStorageInfo.Name);
            var snapshotsInfo = bsManager.GetBoxStorageSnapshotsInfo(boxStorageInfo.MaxSnapshots).Result;


            if(request.LifeTimeValue > snapshotsInfo.AvailableSnapshots)
            {
                throw new Exception($"Not enough snapshots available! Requested: {request.LifeTimeValue} ; Available: {snapshotsInfo.AvailableSnapshots}");
            }

            //Converting model to internal model:
            Helpers.BoxStorage.Models.SnapshotSchedule snapshotSchedule = new Helpers.BoxStorage.Models.SnapshotSchedule();
            snapshotSchedule.minute = request.SnapshotSchedule.Minutes.ToString("00");
            snapshotSchedule.hour = request.SnapshotSchedule.Hours.HasValue ?  request.SnapshotSchedule.Hours.Value.ToString("00") : "*";
            snapshotSchedule.dom = request.SnapshotSchedule.DayOfMonth.HasValue ? request.SnapshotSchedule.DayOfMonth.Value.ToString() : "*";
            snapshotSchedule.dow = request.SnapshotSchedule.DayOfWeek.HasValue ? request.SnapshotSchedule.DayOfWeek.Value.ToString() : "*";
            snapshotSchedule.month = request.SnapshotSchedule.Month.HasValue ? request.SnapshotSchedule.Month.Value.ToString() : "*";

            result = bsManager.CreateSnapshotTask(request.DatasetName, snapshotSchedule, request.LifeTimeValue, request.LifeTimeUnit.ToString(), request.Enabled).Result;

            return result;
        }

        public bool DeleteBoxStorageSnapshotTask(MyDatacenterBoxStorageDeleteSnapshotTaskParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);
            result = bsManager.DeleteSnapshotTask(request.SnapshotTaskId).Result;

            return result;
        }

        public bool EnableBoxStorageSnapshotTask(MyDatacenterBoxStorageEnableSnapshotTaskParameter request)
        {
            bool result = false;
            var readModel = new ReadModels.TECHNO_SERV_ReadModelInterface(UserContext);

            var boxStorageName = readModel.GetBoxStorageNameFromID(request.IdBoxStorage);

            var bsManager = InitBoxStorageManager(boxStorageName);

            result = bsManager.EnableSnapshotTask(request.SnapshotTaskId, request.Enable).Result;

            return result;
        }

        public bool SaveBoxStorageUsedSpaceHistory(MyDatacenterBoxStorageUsedSpaceHistory boxStorageData)
        {
            bool result = false;

            dal.ArubaTechnorailContext.USP_MyDatacenter_SaveBoxStorageUsedSpaceHistory(boxStorageData.BoxStorageID, boxStorageData.HistoryDate, boxStorageData.ArticleID, 
                                                                                        boxStorageData.StorageTotalSpaceAmountGB, boxStorageData.StorageUsedSpaceAmountGB, 
                                                                                        boxStorageData.Error, boxStorageData.UsedSpaceHistoryID);
            result = true;

            return result;
        }

        #region BoxStorage provisioning

        public void EnqueueMyDatacenterBoxStorageProvisioningRequest(int serviceId, int? itemId, DedicatedServerBoxStorageProvisioningType provisioningType, string apiReqJson = null, int? parentId = null, DateTime? executionDate = null, DateTime? boxStorageCurrentExpiryDate = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_EnqueueBoxStorageProvisioningRequest(serviceId, itemId, (int)provisioningType, apiReqJson, parentId, executionDate, boxStorageCurrentExpiryDate);
        }

        public void SetMyDatacenterBoxStorageProvisioningPendingRequest(int pendingRequestId, DateTime? executionDate, string notes, string error = null, string requestJson = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetBoxStorageProvisioningPendingRequest(pendingRequestId, executionDate, notes, error, requestJson);
        }

        public void EvadeMyDatacenterBoxStorageProvisioningPendingRequest(int pendingRequestId, int? itemId, string processMessageResult, bool dontEvadeOrderItem = false, string requestJson = null, DateTime? startCompetenceDate = null, DateTime? endCompetenceDate = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_EvadeBoxStorageProvisioningPendingRequest(pendingRequestId, (dontEvadeOrderItem ? null : itemId), processMessageResult, requestJson, startCompetenceDate, endCompetenceDate);
        }

        public void SetMyDatacenterBoxStorageProvisioningRequest(int requestId, string error, string notes = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetBoxStorageProvisioningRequest(requestId, error, notes);
        }

        public void ActivateServerDedicatiBoxStorage(int id, DateTime? activationDate = null, DateTime? expiryDate = null, string ipAddress = null, string maskSuffix = null, int? duration = null, bool? setAsConfigured = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_ActivateServerDedicatiBoxStorage(id, activationDate, expiryDate, ipAddress, maskSuffix, duration, setAsConfigured);
        }

        public void SetServerDedicatiBoxStorageSizeData(int id, int? maxGBStorageSpace, int? maxDatasets, int? maxSnapshots, bool? includeReplica)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetServerDedicatiBoxStorageSizeData(id, maxGBStorageSpace, maxDatasets, maxSnapshots, includeReplica);
        }

        public void UpgradeServerDedicatiBoxStorage(int serviceId, int? articleId, int? itemId, int? maxGBStorageSpace = null, int? maxDatasets = null, int? maxSnapshots = null, bool? includeReplica = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_UpdateServerDedicatiBoxStorage(serviceId, articleId, itemId, maxGBStorageSpace, maxDatasets, maxSnapshots, includeReplica);
        }

        public void ExtendServerDedicatiBoxStorage(int serviceId, DateTime expiryDate)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_ExtendServerDedicatiBoxStorage(serviceId, expiryDate);
        }

        public void SetServerDedicatiBoxStorageOffline(int serviceId, DateTime? offlineDate = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetServerDedicatiBoxStorageOffline(serviceId, offlineDate);
        }

        public void SetServerDedicatiBoxStorageOnline(int serviceId)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_SetServerDedicatiBoxStorageOnline(serviceId);
        }

        public void DeactivateServerDedicatiBoxStorage(int serviceId, DateTime? deactivationDate = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_DeactivateServerDedicatiBoxStorage(serviceId, deactivationDate);
        }

        public void DeleteServerDedicatiBoxStorage(int serviceId, DateTime? deleteDate = null)
        {
            dal.ArubaTechnorailContext.USP_MyDatacenter_DeleteServerDedicatiBoxStorage(serviceId, deleteDate);
        }

        #endregion BoxStorage provisioning

        #endregion BoxStorage

        #region Helpers

        private Helpers.BoxStorage.BoxStorageManager InitBoxStorageManager(string serviceName)
        {
            string endpoint = ConfigurationManager.AppSettings["BoxStorage.Endpoint"];
            string token = ConfigurationManager.AppSettings["BoxStorage.Token"];
            return new Helpers.BoxStorage.BoxStorageManager(endpoint, token, serviceName);
        }

        #endregion

        #region CloudComputing migration
        //public void InqueueCloudComputing(List<int> IdsOrder)
        //{
        //    foreach(var idOrder in IdsOrder)
        //    {
        //        string sql_query = "INSERT INTO [nome_tabella] IdOrdine, Stato VALUES (@IdOrdine, 0)";
        //        var parameters = new List<SqlParameter>()
        //    {
        //        new SqlParameter()
        //        {
        //            ParameterName = "@IdOrdine",
        //            SqlDbType = System.Data.SqlDbType.Int,
        //            Direction = System.Data.ParameterDirection.Input,
        //            Value = idOrder
        //        },
        //    };

        //        dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql_query, parameters.ToArray());
        //    }


        //}

        public void EnqueueMultiorderIntoMyDatacenterLoginToAruQueue(string IdMultiOrdine, int IdLogin, int? IdCloudComputing, string ErrorLog)
        {


                string sql_query = "INSERT INTO [MyDatacenterLoginToAruQueue] ( IdMultiOrdine, Elaborato, IdLogin, IdCloudComputing, ErrorLog ) VALUES (@IdMultiOrdine, 0, @IdLogin, @IdCloudComputing, @ErrorLog)";
                var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdMultiOrdine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdMultiOrdine
                },
                new SqlParameter()
                {
                    ParameterName = "@ErrorLog",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = ErrorLog
                },
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdLogin
                },
                new SqlParameter()
                {
                    ParameterName = "@IdCloudComputing",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)IdCloudComputing?? SqlInt32.Null
    }
            };

                dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql_query, parameters.ToArray());


}

        public void UpdateMyDatacenterLoginToAruQueue(string IdMultiOrdine, string ErrorLog, bool Elaborato)
        {
            string sql_query = "UPDATE [MyDatacenterLoginToAruQueue] SET [Elaborato] = @Elaborato , [DataElaborazione] = GETDATE() , [ErrorLog]= @ErrorLog WHERE IdMultiOrdine = @IdMultiOrdine";
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@Elaborato",
                    SqlDbType = System.Data.SqlDbType.Bit,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = Elaborato
                },
                new SqlParameter()
                {
                    ParameterName = "@IdMultiOrdine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdMultiOrdine
                },
                new SqlParameter()
                {
                    ParameterName = "@ErrorLog",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = ErrorLog
                }
            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql_query, parameters.ToArray());

        }

        public void MydatacenterIncrementNumRetryARUActivation(int Id)
        {
            string sql_query = "UPDATE [MyDatacenterLoginToAruQueue] SET [NumRetry] = COALESCE(NumRetry,-1)+1  WHERE IdMyDatacenterLoginToAruQueue = @IdMyDatacenterLoginToAruQueue";
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdMyDatacenterLoginToAruQueue",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = Id
                }
            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql_query, parameters.ToArray());
        }

        public void SetCloudComputingIdInMyDatacenterLoginToAruQueue(string IdMultiOrdine, int IdCloudComputing)
        {
            string sql_query = "UPDATE [MyDatacenterLoginToAruQueue] SET [IdCloudComputing] = @IdCloudComputing  WHERE IdMultiOrdine = @IdMultiOrdine";
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdCloudComputing",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdCloudComputing
                },
                new SqlParameter()
                {
                    ParameterName = "@IdMultiOrdine",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = IdMultiOrdine
                }
            };

            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql_query, parameters.ToArray());

        }

        /// <summary>
        /// update cloudDcsUsername by serviceId and type
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="ServiceId"></param>
        /// <param name="CloudDcsUsername"></param>
        public void MyDatacenterUpdateServiceCloudDcsUsername(MyDatacenterModuleType serviceType, decimal ServiceId, string CloudDcsUsername)
        {
            var sql = string.Empty;
            switch (serviceType)
            {
                case MyDatacenterModuleType.Switch:
                    sql = " UPDATE ServerDedicatiSwitch SET [CloudDcsUsername] = @CloudDcsUsername Where IdServerDedicatiSwitch = @ServiceId AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                case MyDatacenterModuleType.Firewall:
                    sql = " UPDATE ServerDedicatiFirewall SET [CloudDcsUsername] = @CloudDcsUsername Where IdServerDedicatiFirewall = @ServiceId  AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                case MyDatacenterModuleType.BoxStorage:
                    sql = " UPDATE ServerDedicatiBoxStorage SET [CloudDcsUsername] = @CloudDcsUsername Where IdServerDedicatiBoxStorage = @ServiceId  AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                case MyDatacenterModuleType.Server:
                    sql = " UPDATE ServerDedicati SET [CloudDcsUsername] = @CloudDcsUsername Where IDServerDedicato = @ServiceId  AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                default:
                    return;

            }
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@ServiceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = ServiceId
                },
                new SqlParameter()
                {
                    ParameterName = "@CloudDcsUsername",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = CloudDcsUsername
                }
            };
            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());

        }

        /// <summary>
        /// update service cloudDcsUsername by idLogin and type
        /// </summary>
        /// <param name="service"></param>
        /// <param name="idLogin"></param>
        /// <param name="UserName"></param>
        public void MyDatacenterUpdateServicesCloudDcsUsernameByServiceType(MyDatacenterModuleType service, int idLogin, string UserName)
        {
            var sql = string.Empty;
            switch (service)
            {
                case MyDatacenterModuleType.Switch:
                    sql = " UPDATE ServerDedicatiSwitch SET [CloudDcsUsername] = @UserName Where IdLogin = @IdLogin  AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                case MyDatacenterModuleType.Firewall:
                    sql = " UPDATE ServerDedicatiFirewall SET [CloudDcsUsername] = @UserName Where IdLogin = @IdLogin  AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                case MyDatacenterModuleType.Server:
                    sql = " UPDATE ServerDedicati SET [CloudDcsUsername] = @UserName Where IdLogin = @IdLogin "+
                        " AND IdServerDedicato NOT IN (SELECT IdServerDedicato FROM ServerDedicatiVDSOpenStack ) AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                case MyDatacenterModuleType.BoxStorage:
                    sql = " UPDATE ServerDedicatiBoxStorage SET [CloudDcsUsername] = @UserName Where IdLogin = @IdLogin  AND ([CloudDcsUsername] IS NULL or [CloudDcsUsername] = '') ";
                    break;
                default:
                    return;

            }
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@IdLogin",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = idLogin
                },
                new SqlParameter()
                {
                    ParameterName = "@UserName",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = UserName
                }
            };
            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());

        }


        public int MyDatacenter_AddMigrationLog(string login)
        {
            var query = @" DECLARE @IdMydatacenterLoginMigrationLog int " +
                " INSERT INTO [MydatacenterLoginMigrationLog] (Login) VALUES (@Login) " +
                " SET @IdMydatacenterLoginMigrationLog = SCOPE_IDENTITY() " +
                " SET @Return = @IdMydatacenterLoginMigrationLog";
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@Login",
                    SqlDbType = System.Data.SqlDbType.NVarChar,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = login
                },
                new SqlParameter()
                {
                    ParameterName = "@Return",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output,
                    Value = null
                }
            };
            var ret = dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(query, parameters.ToArray());
            var resultParam = parameters.FirstOrDefault(p => p.ParameterName == "@Return");
            return resultParam.Value.ToInt();
        }

        public void MyDatacenter_UpdateMigrationLog(int id,string login, bool? success, string error, string note, string username)
        {
            var fieldsToUpdate = new List<string>();
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@Id",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = id
                }
            };

            if (success != null)
            {
                fieldsToUpdate.Add(" Success = @Success ");
                parameters.Add(new SqlParameter() { ParameterName = "@Success", SqlDbType = System.Data.SqlDbType.Bit, Direction = System.Data.ParameterDirection.Input, Value = success });
            }

            if (!string.IsNullOrEmpty(error))
            {
                fieldsToUpdate.Add(" Error = @Error ");
                parameters.Add(new SqlParameter() { ParameterName = "@Error", SqlDbType = System.Data.SqlDbType.NVarChar, Direction = System.Data.ParameterDirection.Input, Value = error });
            }

            if (!string.IsNullOrEmpty(note))
            {
                fieldsToUpdate.Add(" Note = @Note ");
                parameters.Add(new SqlParameter() { ParameterName = "@Note", SqlDbType = System.Data.SqlDbType.NVarChar, Direction = System.Data.ParameterDirection.Input, Value = note });
            }

            if (!string.IsNullOrEmpty(username))
            {
                fieldsToUpdate.Add(" Username = @Username ");
                parameters.Add(new SqlParameter() { ParameterName = "@Username", SqlDbType = System.Data.SqlDbType.VarChar, Direction = System.Data.ParameterDirection.Input, Value = username });
            }

            var query = "UPDATE [MydatacenterLoginMigrationLog] SET "+  string.Join(" , ",fieldsToUpdate) + " WHERE IdMydatacenterLoginMigrationLog = @Id";
            
            dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(query, parameters.ToArray());
        }
        #endregion
    }
}
