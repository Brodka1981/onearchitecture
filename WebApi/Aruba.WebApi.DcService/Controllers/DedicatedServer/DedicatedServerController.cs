using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel;
using System;
using Aruba.Business.DTO;
using Aruba.WebApi.DcService.Controllers.Order;
using System.Linq;
using Aruba.Common.Extensions.Helpers;
using Newtonsoft.Json;
using System.Web;
using System.Web.Http;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.WebApi.DcService.Controllers.DedicatedServer
{
    public class DedicatedServerController : ApiControllerBase
    {
        public ApiResponse<ReadModel.ServerRenewableInfo> GetIsRenewable(int serverId)
        {
            return new ApiResponse<ReadModel.ServerRenewableInfo>
            {
                Success = true,
                Body = new ReadModel.ServerRenewableInfo
                {
                    IsRenewable = true
                }
            };
            //var response = new ApiResponse<ReadModel.ServerRenewableInfo>
            //{
            //    Success = false
            //};

            //try
            //{
            //    var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            //    var results = readModel.IsRenewable(serverId, ServiceTypes.DedicatedServer);

            //    if (!results.ServerID.HasValue || IsCustomer && (!results.CustomerID.HasValue || !UserContext.IDAnagraficaTechnorail.HasValue || results.CustomerID.Value != UserContext.IDAnagraficaTechnorail.Value))
            //        return new ApiResponse<ReadModel.ServerRenewableInfo>(MessageCodesDedicatedServer.VLD_DC_SERVICES_IS_RENEWABLE_INVALID_SERVER);

            //    response.Success = true;
            //    response.Body = readModel.TranslateIsRenewableResult(results);
            //}
            //catch (Exception ex)
            //{
            //    return new ApiResponse<ReadModel.ServerRenewableInfo>(MessageCodesDedicatedServer.ERR_DC_SERVICES_IS_RENEWABLE_KO)
            //    {
            //        ExceptionMessage = ex.ToString()
            //    };
            //}

            //return response;
        }

        public ApiResponse<ReadModel.DedicatedServerInfoResult> GetServers(string serverName = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetListDedicatedServer(UserContext.UserName, serverName, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.DedicatedServerInfoResult>(
                        MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETDEDICATEDSERVERS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.DedicatedServerDetailsInfo> GetServerDetails(int serverId)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerDetailsInfo>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var commReadModel = new COMM_ReadModelInterface(UserContext);

                var result = readModel.GetDedicatedServerDetails(serverId, IsCustomer ? UserContext.IDAnagraficaTechnorail : null, Helper.GetApiRequest()?.ClientIP);
                if (result == null)
                {
                    response.SetMessageCode(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_INACTIVE.AddPar(serverId));
                }
                else
                {
                    result.MonthlyUnitPrice = readModel.CalculateServicePrice(result, MyDatacenterModuleType.Server, 1);

                    if (serverId < 26982) //Old cart
                    {
                        result.RenewAsIs = true;
                    }
                    else if (result.Attributes.Any(a => string.IsNullOrWhiteSpace(a.ProductCode)))
                    {
                        result.RenewAsIs = true;
                    }
                    else
                    {
                        //Find Root Product
                        string rootProduct = null;
                        var prodList = result.Attributes.Select(a => a.ProductCode).ToList();
                        //Get catalog to find Root product
                        var catalog = commReadModel.GetCatalog(null, "Aruba", "DED-SRV", false, null, result.PriceListCode);

                        if (!string.IsNullOrWhiteSpace(result.ProductCode) && result.Attributes.Any(a => a.ProductCode == result.ProductCode))
                        {
                            rootProduct = result.ProductCode;
                        }
                        else
                        {
                            rootProduct = prodList.FirstOrDefault(p => catalog.CatalogRules.Any(c => c.ProductACode == p && c.RuleTypeID == 1));
                        }

                        if (rootProduct != null)
                        {
                            //test if the order must be renew As Is
                            //Test validation 
                            var orderMapped = commReadModel.MapServerDetailToOrderRenew(rootProduct, result.Attributes);
                            var validator = new PostOrderDedicatedServersValidator(this);

                            try
                            {
                                validator.Validate(orderMapped, result.Attributes);
                                result.RenewAsIs = false;

                                var productCategoriesPlesk = DedicatedServerHelpers.GetProductCategoryPlesk();
                                foreach (var prod in result.Attributes)
                                {
                                    if (!productCategoriesPlesk.Contains(prod.ProductCategoryCode) &&
                                        !catalog.Products.Any(p => p.ProductCode == prod.ProductCode))
                                    {
                                        result.RenewAsIs = true;
                                        break;
                                    }
                                }

                                //If article to migrate not exists in PriceList remove article to migrate
                                if (!result.RenewAsIs && result.AutoMigrateProducts != null && result.AutoMigrateProducts.Any())
                                {
                                    var autoMigrateProductsFiltered = new List<ReadModel.DedicatedServerAutoMigrateProduct>();
                                    foreach (var autoMigrateProduct in result.AutoMigrateProducts)
                                    {
                                        var testAttributes = result.Attributes.Where(a => a.ProductCode != autoMigrateProduct.OldProductCodeToMigrate).ToList();
                                        testAttributes.Add(autoMigrateProduct.NewServerDetailsInfoElement);
                                        var testOrderMapped = commReadModel.MapServerDetailToOrderRenew(rootProduct, testAttributes);
                                        try
                                        {
                                            validator.Validate(testOrderMapped, testAttributes);
                                            autoMigrateProductsFiltered.Add(autoMigrateProduct);
                                        }
                                        catch
                                        {

                                        }
                                    }

                                    result.AutoMigrateProducts = autoMigrateProductsFiltered;
                                }
                            }
                            catch
                            {
                                result.RenewAsIs = true;
                            }

                            var raidConfs = readModel.GetDedicatedServerRaidConfigs(serverId);
                            if (raidConfs != null && raidConfs.Any())
                            {
                                foreach (var raidConf in raidConfs)
                                {
                                    if (result.RaidConfigurations == null)
                                        result.RaidConfigurations = new List<ReadModel.RaidConfigurationBase>();

                                    var hddFound = result.Attributes.FirstOrDefault(x => x.ProductCode == raidConf.ProductCode);
                                    if (hddFound != null)
                                    {
                                        result.RaidConfigurations.Add(new ReadModel.RaidConfigurationBase()
                                        {
                                            ProductCode = raidConf.ProductCode,
                                            Quantity = hddFound.Quantity,
                                            RaidType = raidConf.RaidType
                                        });
                                    }
                                    else
                                    {
                                        var hddprod = catalog.BaseConfigurations.FirstOrDefault(x => x.MainProductCode == rootProduct)?.Products.FirstOrDefault(x => x.ProductCode.Contains("HDD"));
                                        if (hddprod == null)
                                            continue;

                                        result.RaidConfigurations.Add(new ReadModel.RaidConfigurationBase()
                                        {
                                            Quantity = hddprod.Quantity,
                                            RaidType = raidConf.RaidType
                                        });
                                    }
                                }
                            }
                        }
                        else
                        {
                            result.RenewAsIs = true;
                        }
                    }

                    response.Success = true;
                    response.Body = result;
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerDetailsInfo>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<List<ReadModel.ServerRenewInfo>> GetServerRenewInfo(string body)
        {
            try
            {
                List<ReadModel.ServerRenewInfo> serverRenewInfoList = JsonConvert.DeserializeObject<List<ReadModel.ServerRenewInfo>>(body);

                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var response = new ApiResponse<List<ReadModel.ServerRenewInfo>>();
                response.Body = readModel.GetServerRenewInfo(serverRenewInfoList);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.ServerRenewInfo>>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GET_SERVER_RENEW_INFO)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<bool> RebootServer(RebootServerInfo rebootParams)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var cReadModel = new COMM_ReadModelInterface(UserContext);
                COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

                var serverDetails = tReadModel.GetDedicatedServerDetails(rebootParams.ServerId);
                List<int> articlesId = tReadModel.GetDedicatedServerArticles(rebootParams.ServerId);

                if (!UserContext.IDAnagraficaTechnorail.HasValue || !tReadModel.IsOwnerOfDedicatedServer(rebootParams.ServerId, UserContext.IDAnagraficaTechnorail.Value))
                    return new ApiResponse<bool>(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER);
                
                if (cReadModel.IsManagedServer(articlesId))
                    return new ApiResponse<bool>(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_IS_MANAGED);

                if (cReadModel.IsWebMatrixServer(articlesId))
                    return new ApiResponse<bool>(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_IS_WEBMATIX);

                if (!tReadModel.IsDedicatedServerOnline(rebootParams.ServerId))
                    return new ApiResponse<bool>(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_IS_OFFLINE);

                if (tReadModel.IsServerRestarting(rebootParams.ServerId, 1))
                    return new ApiResponse<bool>(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_IS_REBOOTING);

                if (serverDetails != null && serverDetails.DateOffLine?.Date < DateTime.Now.Date)
                    return new ApiResponse<bool>(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_SERVICE_EXPIRED);

                response.Success = true;
                response.Body = true;

                if (!rebootParams.CheckOnly)
                    tReadModel.AddRestartRequest(rebootParams.ServerId, 1, Helper.GetApiRequest().ClientIP, UserContext.UserName);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesDedicatedServer.ERR_REBOOT_SERVER_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<IEnumerable<ReadModel.UsedSpaceData>> GetStatistics(int serverId, DateTime startDate, DateTime? endDate = null)
        {
            var response = new ApiResponse<IEnumerable<ReadModel.UsedSpaceData>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetStatistics(serverId, startDate, endDate);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudBackup.ERR_CLOUDBACKUP_GET_STATISTICS_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> RestoreBackupAccount(RestoreBackupAccount restoreBackupAccount)
        {
            ApiResponse<bool> response = null;

            try
            {
                var validator = new RestoreBackupAccountValidator(this);
                validator.Validate(restoreBackupAccount);

                TECHNO_SERV_ReadModelInterface readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var backupAccountId = readModel.GetBackupAccountId(restoreBackupAccount.ServerId);
                if (backupAccountId == null)
                {
                    throw new WorkflowOperationException(MessageCodesCloudBackup.VLD_CLOUDBACKUP_BACKUPID_IS_NULL);
                }

                response = ExecuteWorkflow<RestoreBackupAccountParameter, bool>(new RestoreBackupAccountParameter() { BackupAccountId = backupAccountId.Value });
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloudBackup.ERR_CLOUDBACKUP_RESTORE_ACCOUNT_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.BackupAccount> GetBackupAccount(int serverId)
        {
            ApiResponse<ReadModel.BackupAccount> response = null;

            try
            {
                TECHNO_SERV_ReadModelInterface readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var result = readModel.GetBackupAccount(serverId);
                response = new ApiResponse<ReadModel.BackupAccount>
                {
                    Body = result,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.BackupAccount>(
                        MessageCodesCloudBackup.ERR_CLOUDBACKUP_GET_BACKUP_ACCOUNT)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.DcServiceCustomerStateInfo> GetCustomerStateByOrderId(int orderId)
        {
            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var response = new ApiResponse<ReadModel.DcServiceCustomerStateInfo>();
                response.Body = readModel.GetDcServiceCustomerStateByOrderId(orderId);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DcServiceCustomerStateInfo>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GET_CUSTOMER_STATE_INFO)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<ReadModel.DedicatedServerInfoResult> GetEnterpriseDedicatedServers(string serverName = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetEnterpriseDedicatedServers(UserContext.UserName, serverName, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.DedicatedServerInfoResult>(
                        MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETDEDICATEDSERVERS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }
    }
}