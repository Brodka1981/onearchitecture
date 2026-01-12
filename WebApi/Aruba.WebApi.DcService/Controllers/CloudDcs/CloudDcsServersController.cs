using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common.CloudDcs;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Aruba.WebApi.DcService.Controllers.Order;
using Aruba.Common.Extensions.Helpers;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.WebApi.DcService.Controllers.CloudDcs
{
    public class CloudDcsServersController : CloudDcsBaseController
    {
        #region GET Actions

        //route: CloudDcsServers/GetList
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsServer>> GetList(string searchString = null, string sortBy = null, string sortMode = null, int? pageSize = null, int? offset = null)
        {

            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsServer>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCloudDcsServers(searchString, sortBy, sortMode, pageSize, offset);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsServers/GetDetail
        [HttpGet]
        public ApiResponse<CloudDcsServerDetails> GetDetail(int id)
        {                                         
            var response = new ApiResponse<CloudDcsServerDetails>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var srvDetail = readModel.GetCloudDcsServerDetails(id);

                #region determining MonthlyUnitPrice, RenewAsIs status, Plesk Licenses and AutoRenew Info
                
                //retrieve CloudDcsDEdicatedServerDetailsInfo
                var dedSrvDetInfo = readModel.GetCloudDcsDedicatedServerDetailsInfo(id, UserContext.IDAnagraficaTechnorail.Value, srvDetail.Status);
                if (dedSrvDetInfo == null)
                {
                    throw new CloudDcsException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVER_NOTFOUND.AddPar(srvDetail.Id));
                }

                //evaluate renewasis status
                dedSrvDetInfo.RenewAsIs = EvaluateServerRenewAsIs(dedSrvDetInfo);

                
                //evaluate server renewability and upgradeability status
                var renewAllowed = false;
                var renewUpgradeAllowed = false;
                var upgradeAllowed = false;
                EvaluateServerRenewUpgradeStatus(dedSrvDetInfo, out renewAllowed, out renewUpgradeAllowed, out upgradeAllowed);

                //load plesk licenses info if need
                List<CloudDcsPleskLicenseInfo> pleskLicensesInfo = null;
                if (dedSrvDetInfo.HasPleskLicense && dedSrvDetInfo.IsPleskLicenseActive) {
                    pleskLicensesInfo = readModel.GetCloudDcsServerPleskLicensesInfo(id);
                }

                //set auto-renew related properties
                srvDetail.AutoRenewAllowed = true;
                if (dedSrvDetInfo.CustomPriceListInfo != null && !dedSrvDetInfo.CustomPriceListInfo.IsConfigurationExpired) {
                    srvDetail.AutoRenewAllowed = !dedSrvDetInfo.CustomPriceListInfo.ConfigurationDisableAutoRenew;
                }
                if (srvDetail.AutoRenewAllowed && srvDetail.AutoRenewEnabled && srvDetail.AutoRenewInfo != null) {
                    srvDetail.AutoRenewInfo.DeviceId = dedSrvDetInfo.DeviceID.Value;
                    srvDetail.AutoRenewInfo.DeviceType = (Business.ReadModel.Enums.DeviceType)dedSrvDetInfo.DeviceType.Value;
                }

                //add all these details info in the result model
                srvDetail.MonthlyUnitPrice = dedSrvDetInfo.MonthlyUnitPrice ?? 0.00M;
                srvDetail.RenewAllowed = renewAllowed;
                srvDetail.RenewUpgradeAllowed = renewUpgradeAllowed;
                srvDetail.UpgradeAllowed = upgradeAllowed;
                srvDetail.PleskLicensesInfo = pleskLicensesInfo ?? new List<CloudDcsPleskLicenseInfo>();
                
                #endregion 

                response.Body = srvDetail;
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //Informazioni DNS
        //route: CloudDcsServers/GetReverseDNS
        [HttpGet]
        public ApiResponse<CloudDcsPaginatedList<CloudDcsReverseDns>> GetReverseDNS(int id, string searchString = null, int? offset = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<CloudDcsPaginatedList<CloudDcsReverseDns>>
            {
                Success = false
            };

            var request = new DTO.CloudDcsReverseDnsRequest()
            {
                ServiceId = id,
                ServiceType = DTO.Enums.CloudDcsServiceType.Server,
                SearchString = searchString,
                Offset = offset,
                PageSize = pageSize,
                SortBy = sortBy,
                SortMode = sortMode
            };

            //TODO: Check on server owner and then execute workflow

            try
            {
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                tReadModel.EnsureServiceOwnership(id, DTO.Enums.MyDatacenterModuleType.Server);

                var readModel = new CUST_ReadModelInterface(UserContext);
               
                response.Body = readModel.GetCloudDcsServiceIPsForReverseDNS(Helper.GetApiRequest(), UserContext.IDLoginTechnorail.Value, request);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }


        //route: CloudDcsServers/GetAvailableModels
        [HttpGet]
        public ApiResponse<List<CloudDcsCatalogCategory>> GetAvailableModels()
        {
            var response = new ApiResponse<List<CloudDcsCatalogCategory>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var serverCategories = ConfigurationManager.AppSettings["CloudDcs_Models_ServerCategories"]?.Split(',');

                response.Body = readModel.GetCloudDcsAvailableModels(serverCategories);
                response.Success = true;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        #endregion

        #region POST Actions

        //route: CloudDcsServers/PostReboot
        [HttpPost]
        public ApiResponse<bool> PostReboot([FromBody] DTO.CloudDcsServerPostReboot request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false };

            var workflowParam = new DTO.CloudDcsServerPostRebootParameter(request, Helper.GetApiRequest().ClientIP, UserContext.ProviderLogin);

            try
            {
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                tReadModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Server);

                response = ExecuteWorkflowEx<DTO.CloudDcsServerPostRebootParameter, bool>(workflowParam, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsServerPostReboot", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsServers/PostSetCustomName
        [HttpPost]
        public ApiResponse<bool> PostSetCustomName([FromBody] DTO.CloudDcsSetCustomName request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                readModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Server);

                var workflowParam = new DTO.CloudDcsSetServiceCustomNameParameter(request, DTO.Enums.MyDatacenterModuleType.Server);
                response = ExecuteWorkflowEx<DTO.CloudDcsSetServiceCustomNameParameter, bool>(workflowParam, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsSetServiceCustomName", false);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //Riassegnazione indirizzo ip
        [HttpPost]
        public ApiResponse<bool> PostReverseDNS([FromBody] DTO.CloudDcsSetReverseDns reverseDns)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                response = readModel.SetMyDatacenterReverseDNS(Helper.GetApiRequest(), UserContext.UserName, reverseDns.IPAddressID, reverseDns.Hosts, reverseDns.CustomName);
                if (response.Success)
                {
                    response.Body = true;
                }

                return response;
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsServers/PostDeletePleskLicense
        [HttpPost]
        public ApiResponse<bool> PostDeletePleskLicense([FromBody] DTO.CloudDcsDeletePleskLicense request)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Body = false };


            try
            {
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                tReadModel.EnsureServiceOwnership(request.Id, DTO.Enums.MyDatacenterModuleType.Server);

                var param = new DTO.RequestTerminateKey()
                {
                    LicenseCode = request.LicenseCode,
                    IsCustomerRequest = false, //evita controllo owner, in teoria dobbiamo farlo a priori
                    NameTabService = "serverdedicati",
                    ServiceID = request.Id,
                    OperatorTermination = UserContext.UserName
                };

                response = ExecuteWorkflowEx<DTO.RequestTerminateKey, bool>(param, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.CloudDcs.WFCloudDcsDeletePleskLicense", false);
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        //route: CloudDcsServers/SetAutoRenew
        [HttpPost]
        public ApiResponse<bool> PostSetAutoRenew([FromBody] DTO.CloudDcsSetAutoRenewParameter par)
        {
            ApiResponse<bool> response = new ApiResponse<bool>() { Success = false, Body = false };

            try
            {
                var validator = new CloudDcsSetAutoRenewValidator(this, DTO.Enums.MyDatacenterModuleType.Server);
                validator.Validate(par);

                response = CloudDcsSetAutoRenew(DTO.Enums.MyDatacenterAutoRenewModuleType.DedicatedServer, par);
            }
            catch (CloudDcsException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCloudDcs.ERR_CLOUDDCS_GENERIC);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
        
        #endregion


        #region private methods
        private bool EvaluateServerRenewAsIs(DedicatedServerDetailsInfo dedSrvDetInfo)
        {

            var commReadModel = new COMM_ReadModelInterface(UserContext);
            commReadModel.InitializeCatalogData("Aruba", null);

            var renewAsIs = false;

            if (dedSrvDetInfo.LinkID < 26982) //Old cart
            {
                renewAsIs = true;
            }
            else if (dedSrvDetInfo.Attributes.Any(a => string.IsNullOrWhiteSpace(a.ProductCode)))
            {
                renewAsIs = true;
            }
            else
            {
                //Find Root Product
                string rootProduct = null;
                var prodList = dedSrvDetInfo.Attributes.Select(a => new { code = a.ProductCode, id = a.ProductId }).ToList();

                if (!string.IsNullOrWhiteSpace(dedSrvDetInfo.ProductCode) && dedSrvDetInfo.Attributes.Any(a => a.ProductCode == dedSrvDetInfo.ProductCode))
                {
                    rootProduct = dedSrvDetInfo.ProductCode;
                }
                else
                {
                    rootProduct = prodList.FirstOrDefault(p => COMM_ReadModelInterface.CatalogRulesCache.Any(c => c.Value.Any(r => r.ProductAID == p.id && r.CatalogRuleTypeID == 1))).code;
                }

                if (rootProduct != null)
                {
                    //test if the order must be renew As Is
                    var orderMapped = commReadModel.MapServerDetailToOrderRenew(rootProduct, dedSrvDetInfo.Attributes);
                    var validator = new PostOrderDedicatedServersValidator(this);

                    try
                    {
                        validator.Validate(orderMapped, dedSrvDetInfo.Attributes);
                        var catalog = commReadModel.GetCatalog(null, "Aruba", "DED-SRV", false, null, dedSrvDetInfo.PriceListCode);

                        renewAsIs = false;

                        var productCategoriesPlesk = DedicatedServerHelpers.GetProductCategoryPlesk();
                        foreach (var prod in dedSrvDetInfo.Attributes)
                        {
                            if (!productCategoriesPlesk.Contains(prod.ProductCategoryCode) &&
                                !catalog.Products.Any(p => p.ProductCode == prod.ProductCode))
                            {
                                renewAsIs = true;
                                break;
                            }
                        }
                    }
                    catch
                    {
                        renewAsIs = true;
                    }

                }
                else
                {
                    renewAsIs = true;
                }
            }

            return renewAsIs;
        }

        private void EvaluateServerRenewUpgradeStatus(CloudDcsDedicatedServerDetailsInfo dedSrvDetInfo, out bool renewAllowed, out bool renewUpgradeAllowed, out bool upgradeAllowed)
        {

            renewAllowed = renewUpgradeAllowed = upgradeAllowed = true;

            //unevaded items include also unpaid orders and processing sepa payments (payment status = 7)
            if (dedSrvDetInfo.HasUnEvadedItems)
            {
                renewAllowed = renewUpgradeAllowed = upgradeAllowed = false;
            }

            //renewAsIs || suspended
            else if (dedSrvDetInfo.RenewAsIs || dedSrvDetInfo.CloudDcsServerStatus == CloudDcsServerStatus.Suspended)
            {
                renewUpgradeAllowed = upgradeAllowed = false;
            }

            //all active (...and not renewAsIs)
            else
            {
                //if any plesk license is being activated, the upgrade is not allowed
                if (dedSrvDetInfo.HasPleskLicense && !dedSrvDetInfo.IsPleskLicenseActive)
                {
                    renewUpgradeAllowed = upgradeAllowed = false;
                }
                else
                {
                    //if the remaining days until service expiration is lower then the configured threshold, the upgrade is not allowed
                    var upgradeThreshold = TECHNO_SERV_ReadModelInterface.CLOUDDCS_SERVICES_UPGRADETHRESHOLD;
                    var dayToExpiring = (int)dedSrvDetInfo.ExpiringOnUTC?.Subtract(DateTime.UtcNow).TotalDays;
                    if (dayToExpiring <= upgradeThreshold)
                    {
                        renewUpgradeAllowed = upgradeAllowed = false;
                    }
                }
            }

            //if service is bound to a custom pricelist and its configuration is not expired then evaluate custom pricelist rules about renewability and upgradability for that service
            var customPricelist = dedSrvDetInfo.CustomPriceListInfo;
            if (customPricelist != null && !customPricelist.IsConfigurationExpired)
            {
                //check RENEWAL policy 
                renewAllowed = renewAllowed && (customPricelist.ConfigurationValidityRenewEndUtc.HasValue ? customPricelist.ConfigurationValidityRenewEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check UPGRADE policy 
                upgradeAllowed = renewUpgradeAllowed = upgradeAllowed && renewUpgradeAllowed && (customPricelist.ConfigurationValidityUpgradeEndUtc.HasValue ? customPricelist.ConfigurationValidityUpgradeEndUtc.Value.Date > DateTime.UtcNow.Date : true);

                //check MAX-EXPIRY-DATE policy (in order to allow the service renew you need to check against the configured MAX-EXPIRY-DATE the service expiration date incremented by 1 month)
                renewAllowed = renewAllowed && (customPricelist.ConfigurationMaxExpireUtc.HasValue ? customPricelist.ConfigurationMaxExpireUtc.Value.Date >= dedSrvDetInfo.ExpiringOnUTC.Value.Date.AddMonths(1) : true);

                if (!renewAllowed)
                {
                    renewUpgradeAllowed = false;
                }
            }
        }

        #endregion private methods
    }
}