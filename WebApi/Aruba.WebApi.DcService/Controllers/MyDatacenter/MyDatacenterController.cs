using Aruba.Workflow.WebApi.Entities;
using System.Collections.Generic;
using Aruba.Interfaces.ReadModel;
using System;
using Aruba.Interfaces.Common;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using System.Web.Http;
using Aruba.WebApi.DcService.Controllers.Order;
using System.Linq;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Business.DTO;

namespace Aruba.WebApi.DcService.Controllers.MyDatacenter
{
    public class MyDatacenterController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<bool> IsCustomerMyDatacenterMigrated()
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                int? loginID = UserContext.IDLoginTechnorail;
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.IsCustomerMyDatacenterMigrated(loginID.Value);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_GENERIC)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<bool> GetCustomerHasModules(MyDatacenterModuleType moduleType)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                int? loginID = UserContext.IDLoginTechnorail;
                if (loginID.HasValue)
                {
                    var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                    response.Body = readModel.GetCustomerHasModules(moduleType, loginID.Value);
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_GENERIC)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.MyDatacenterCustomerStateInfo> GetCustomerStateByMultiOrderId(string multiOrderId)
        {
            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var response = new ApiResponse<ReadModel.MyDatacenterCustomerStateInfo>();
                response.Body = readModel.GetMyDatacenterCustomerStateByMultiOrderId(multiOrderId);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.MyDatacenterCustomerStateInfo>(MessageCodesMyDatacenter.ERR_MYDC_GET_CUSTOMER_STATE_INFO)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [HttpGet]
        public ApiResponse<PaginatedResult<ReadModel.MyDatacenterModule>> GetCustomerModules(string moduleName = null, string sortBy = null, string sortMode = null, Nullable<int> datacenterId = null, Nullable<int> pageSize = null, Nullable<int> pageNum = null)
        {
            var response = new ApiResponse<PaginatedResult<ReadModel.MyDatacenterModule>>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCustomerMyDatacenterModules(UserContext.IDLoginTechnorail, moduleName, datacenterId, sortBy, sortMode, pageSize, pageNum);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<PaginatedResult<ReadModel.MyDatacenterModule>>(MessageCodesMyDatacenter.ERR_MYDC_GENERIC)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<PaginatedResult<ReadModel.MyDataCenterProject>> GetCustomerMyDatacenterProjects(string projectName = null, string sortBy = null, string sortMode = null, Nullable<int> pageSize = null, Nullable<int> pageNum = null)
        {
            var response = new ApiResponse<PaginatedResult<ReadModel.MyDataCenterProject>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);


                response.Body = readModel.GetCustomerMyDataCenterProjects(UserContext.IDLoginTechnorail, projectName, sortBy, sortMode, pageSize, pageNum);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<PaginatedResult<ReadModel.MyDataCenterProject>>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.MyDatacenterProjectLite>> GetCustomerMyDataCenterProjectsLite()
        {
            var response = new ApiResponse<List<ReadModel.MyDatacenterProjectLite>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCustomerMyDataCenterProjectsLite(UserContext.IDLoginTechnorail.Value);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.MyDatacenterProjectLite>>(MessageCodesMyDatacenter.ERR_MYDC_GENERIC)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;

        }

        [HttpGet]
        public ApiResponse<List<ReadModel.MyDatacenterModuleLight>> GetCustomerMyDataCenterModulesLite()
        {
            var response = new ApiResponse<List<ReadModel.MyDatacenterModuleLight>>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                response.Body = readModel.GetCustomerMyDataCenterModulesLite(UserContext.IDLoginTechnorail.Value);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.MyDatacenterModuleLight>>(MessageCodesMyDatacenter.ERR_MYDC_GENERIC)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;

        }

        [HttpGet]
        public ApiResponse<ReadModel.MyDataCenterProjectDetails> GetDataCenterProjectDetail(int dataCenterProjectId)
        {
            var response = new ApiResponse<ReadModel.MyDataCenterProjectDetails>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(dataCenterProjectId, MyDatacenterModuleType.Project, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                response.Body = readModel.GetMyDataCenterProjectDetails(dataCenterProjectId, true, true);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.MyDataCenterProjectDetails>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        /// <summary>
        /// Executes only the catalog validation, verifying that each order item belongs to the right catalog.
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        [HttpPost]
        public ApiResponse<bool> ValidateCatalog([FromBody] DTO.MyDatacenterOrder order)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                var myDatacenterValidator = new MyDatacenterValidator(this);
                myDatacenterValidator.TryToCheckCatalog(order);
                response.Success = response.Body = true;
            }
            catch (WorkflowOperationException ex)
            {
                return
                    new ApiResponse<bool>(ex.MessageCode)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_GENERIC)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.PostOrderMyDatacenterResult> PostOrderMyDatacenter([FromBody] DTO.MyDatacenterOrder order, bool? validateOnly = false, bool? sendMail = null)
        {
            var myDatacenterOrderInternal = new DTO.MyDatacenterOrderInternal();
            var response = new ApiResponse<ReadModel.PostOrderMyDatacenterResult>();
            var readInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            sendMail = sendMail ?? true;
            bool isActive1MonthOffer = false;

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var autoEvadeArticles = new List<DTO.DcServiceAutoEvadeArticle>();

            try
            {
                if(!string.IsNullOrWhiteSpace(order.BundleCode))
                {
                    
                    if(!technoReadModelInterface.ProjectBundleExists(order.BundleCode))
                    {
                        throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_CLOUDDCS_SAVEORDER_BUNDLE);
                    }
                }

                var serverValidator = new PostOrderDedicatedServersValidator(this);
                var myDatacenterValidator = new MyDatacenterValidator(this);
                //launch validator for all orders except server:
                myDatacenterValidator.Validate(order);

                //Adding project reference:
                myDatacenterOrderInternal.ProjectData.ProjectID = order.ProjectID;
                myDatacenterOrderInternal.ProjectData.ProjectName = order.ProjectName;
                myDatacenterOrderInternal.ProjectData.RenewProjectId = order.RenewProjectId;
                myDatacenterOrderInternal.ProjectData.BundleCode = order.BundleCode;

                //evaluate the pricelistcode only for first order
                FirstOrderPriceList firstOrderPriceList = null;
                if (order.IsFirstMultiOrder) {
                    var customPriceListInfo = readModelInterface.GetCustomPriceListInfoByUser(UserContext.UserName, "DED-SRV");
                    if (customPriceListInfo != null)
                    {
                        //if the user owner of this order is bound to a custom pricelist then retrieve the custom pricelist code 
                        firstOrderPriceList = new FirstOrderPriceList(customPriceListInfo.PriceListCode, customPriceListInfo.ConfigurationCode);
                    }
                    else
                    {
                        var priceList = readModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", DateTime.Now);
                        if (priceList != null)
                        {
                            firstOrderPriceList = new FirstOrderPriceList(priceList.PriceListCode);
                        }
                    }
                }

                //Operations for each server (DedicatedServer or Housing):
                foreach (DTO.MyDatacenterModuleOrder moduleOrder in order.ModuleOrders.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.Server || x.ModuleType == DTO.Enums.MyDatacenterModuleType.Housing))
                {
                    var isRenewal = moduleOrder.ServiceID.HasValue;
                    int? serviceTypeID = null;
                    switch (moduleOrder.ModuleType)
                    {
                        case DTO.Enums.MyDatacenterModuleType.Server:
                            serviceTypeID = 1;
                            break;
                        case DTO.Enums.MyDatacenterModuleType.Housing:
                            serviceTypeID = 2;
                            break;
                    }


                    Business.ReadModel.ServerBaseInfo serverInfo = null;
                    List<Business.ReadModel.ServerDetailsInfoElement> serverDetails = null;

                    bool isNotModificableRenewOrder = moduleOrder.ServiceID.HasValue && moduleOrder.Duration > 0 && moduleOrder.OrderElements == null;
                    DTO.MyDatacenterServerOrderInternal myDatacenterServerOrder = null;
                    DTO.OrderElement rootElement = null;
                    var rootElementCategory = readInterface.GetRootElementCategory(moduleOrder, order.BrandCode, out rootElement);

                    if (isRenewal)
                    {
                        ServiceTypes serviceType;
                        if (!serviceTypeID.HasValue || !Enum.TryParse(serviceTypeID.Value.ToString(), out serviceType))
                        {
                            throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SERVICETYPEID_NOT_PROVIDED_OR_INVALID);
                        }

                        serverInfo = readInterface.EvaluateRenewal(moduleOrder, serviceType, moduleOrder.ServiceID, moduleOrder.Duration, out autoEvadeArticles, out serverDetails);

                        if (serverInfo == null)
                        {
                            throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_GETSERVERDETAILS_INACTIVE.AddPar(moduleOrder.ServiceID, (int)serviceType));
                        }

                        isActive1MonthOffer = serverInfo.IsActive1MonthOffer;
                        
                    }

                    //this is a renewal; server info are extracted in the previous if statement, throwing an exception if they are null.
                    if (isNotModificableRenewOrder)
                    {
                        myDatacenterServerOrder = readInterface.GenerateOrderAsIs(serverInfo, serverDetails, rootElementCategory, serviceTypeID, moduleOrder.Duration, sendMail, order.VoucherCode);
                    }
                    else
                    {
                        var myDCInternalOrder = new DTO.MyDatacenterModuleOrderInternal(moduleOrder, order.ContractSignatures, UserContext.IDLoginTechnorail, UserContext.IDAnagraficaTechnorail, UserContext.CompanyCode, order.BrandCode, order.PaymentID);
                        var internalOrder = myDCInternalOrder.MapToCustomerOrderInternal();

                        //var serverDetails = serverInfo == null ? null : serverInfo.Attributes;
                        serverValidator.Validate(internalOrder.Order, serverDetails);

                        if (!validateOnly.HasValue || !validateOnly.Value)
                        {
                            myDatacenterServerOrder = readInterface.GenerateOrder(internalOrder, serverInfo, serverDetails, order.CustomerInvoiceIdentity, autoEvadeArticles,
                                                               rootElementCategory, isRenewal, order.VoucherCode, moduleOrder.ServiceID, serviceTypeID, moduleOrder.Duration, sendMail,
                                                               firstOrderPriceList);

                            if (moduleOrder != null && moduleOrder.OrderElements != null)
                            {
                                foreach (var element in moduleOrder.OrderElements)
                                {
                                    var category = readModelInterface.GetProductCategoryCode(element.ProductCode, order.BrandCode);
                                    
                                    if (category == "LOCATION")
                                    {
                                        var articleId = readModelInterface.GetTechnorailArticleIdByCommSysProductCode(element.ProductCode);
                                        myDatacenterServerOrder.ServerPositionArticleId = articleId;
                                        //break;
                                    }

                                    if(category.Equals("OS-FRAMEWORK"))
                                    {
                                        myDatacenterServerOrder.hasAIFrameworkOS = true;
                                    }

                                }
                            }

                            //VDS pwd
                            if (rootElementCategory == "VDS-OPENSTACK")
                            {
                                myDatacenterServerOrder.IsVDSServer = true;

                                if (rootElement.ProvisioningParameters != null && !isRenewal)
                                {
                                    var provPar = rootElement.ProvisioningParameters.FirstOrDefault(pp => pp.ParameterName == "VDS_Terces");
                                    if (provPar != null)
                                    {
                                        myDatacenterServerOrder.CryptedVDSPwd = provPar.ParameterValue;
                                    }
                                    else
                                    {
                                        throw new Exception("VDS First Purchase pwd not provided");
                                    }
                                }
                                else if (!isRenewal)
                                {
                                    throw new Exception("VDS First Purchase pwd not provided");
                                }
                            }
                        }
                        else
                        {
                            response.Success = true;
                        }
                    }

                    if (myDatacenterServerOrder != null)
                    {
                        myDatacenterOrderInternal.ServerOrders.Add(myDatacenterServerOrder);
                    }
                }

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    //Operations for each Switch ordered:
                    foreach (var moduleOrder in order.ModuleOrders.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.Switch))
                    {
                        DTO.MyDatacenterSwitchOrderInternal internalOrder = new DTO.MyDatacenterSwitchOrderInternal(moduleOrder, order.ContractSignatures, UserContext.IDLoginTechnorail, UserContext.IDAnagraficaTechnorail, UserContext.CompanyCode, order.BrandCode, order.PaymentID, firstOrderPriceList, order.VoucherCode);

                        //SWAAS
                        var productCode = moduleOrder.OrderElements?.FirstOrDefault()?.ProductCode;
                        if(string.IsNullOrEmpty(productCode)) {
                            var currentService = technoReadModelInterface.GetDedicatedServerSwitchDetails(moduleOrder.ServiceID.Value, true);
                            productCode = currentService?.ProductCode;
                        }

                        if (readModelInterface.GetProductCategoryCode(productCode, order.BrandCode) == "SWAAS") {
                            internalOrder.IsSwitchAsAService = true;
                        }

                        //TO DO: SOME CHANGES?
                        myDatacenterOrderInternal.SwitchOrders.Add(internalOrder);
                    }

                    //Firewall NEEDS EXTRA PARAMETER in ProvisioningParameter name
                    foreach (var moduleOrder in order.ModuleOrders.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.Firewall))
                    {
                        DTO.OrderElementProvisioningParameter modeSettingParam = new DTO.OrderElementProvisioningParameter();

                        if (!moduleOrder.ServiceID.HasValue)
                        {
                            //check of ModeSetting on new orders only:
                            modeSettingParam = moduleOrder.OrderElements.First().ProvisioningParameters.Where(x => x.ParameterName == "ModeSetting").FirstOrDefault();
                            if (modeSettingParam == null)
                            {
                                throw new Exception("NO ModeSetting for firewall");
                            }
                        }

                        DTO.MyDatacenterFirewallOrderInternal internalOrder = new DTO.MyDatacenterFirewallOrderInternal(moduleOrder, order.ContractSignatures, modeSettingParam.ParameterValue, UserContext.IDLoginTechnorail, UserContext.IDAnagraficaTechnorail, UserContext.CompanyCode, order.BrandCode, order.PaymentID, firstOrderPriceList, order.VoucherCode);

                        //TO DO: SOME CHANGES?
                        myDatacenterOrderInternal.FirewallOrders.Add(internalOrder);
                    }

                    //Operations for each Cloud Backup ordered:
                    foreach (var moduleOrder in order.ModuleOrders.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.CloudBackup))
                    {
                        DTO.MyDatacenterCloudBackupOrderInternal internalOrder = new DTO.MyDatacenterCloudBackupOrderInternal(moduleOrder, order.ContractSignatures, UserContext.IDLoginTechnorail, UserContext.IDAnagraficaTechnorail, UserContext.CompanyCode, order.BrandCode, order.PaymentID, firstOrderPriceList, order.VoucherCode);

                        myDatacenterOrderInternal.BackupOrders.Add(internalOrder);
                    }

                    //Operations for each Box Storage ordered:
                    foreach (var moduleOrder in order.ModuleOrders.Where(x => x.ModuleType == DTO.Enums.MyDatacenterModuleType.BoxStorage))
                    {
                        DTO.MyDatacenterBoxStorageOrderInternal internalOrder = new DTO.MyDatacenterBoxStorageOrderInternal(moduleOrder, order.ContractSignatures, UserContext.IDLoginTechnorail, UserContext.IDAnagraficaTechnorail, UserContext.CompanyCode, order.BrandCode, order.PaymentID, firstOrderPriceList, order.VoucherCode);

                        myDatacenterOrderInternal.BoxStorageOrders.Add(internalOrder);
                    }

                    myDatacenterOrderInternal.CustomerInvoiceIdentity = order.CustomerInvoiceIdentity;

                    myDatacenterOrderInternal.EnableAutoRenew = order.EnableAutoRenew;

                    var workflowResult = ExecuteWorkflowEx<DTO.MyDatacenterOrderInternal, ReadModel.PostOrderMyDatacenterResult>(myDatacenterOrderInternal,
                                                                                                "Aruba.Workflow.ArubaWF.DcServices",
                                                                                                "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSaveOrderMyDatacenter",
                                                                                                false);
                     
                    response = new ApiResponse<ReadModel.PostOrderMyDatacenterResult>(workflowResult);

                    if (workflowResult.Success && workflowResult.Body != null)
                    {
                        response.Body = new ReadModel.PostOrderMyDatacenterResult()
                        {
                            MultiOrderId = workflowResult.Body.MultiOrderId,
                        };
                    }
                }
                else
                {
                    response.Success = true;
                }
            }
            catch (LockedAddonException ex)
            {
                response.SetMessageCode(MessageCodesDcsOrder.VLD_DCSORDER_LOCKED_ADDONS);
                response.ExceptionMessage =
                    String.Join(", ", ex.LockedAddons.Select(lockedAddon =>
                    {
                        if (lockedAddon.Key == 0)
                        {
                            return String.Format("Element number: {0} and Product code: {1}", lockedAddon.Key, lockedAddon.Value);
                        }
                        else
                        {
                            return String.Format("Missing product with Product code: {0}", lockedAddon.Value);
                        }
                    }));
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.SetModuleCustomNameResult> PostSetModuleCustomName([FromBody]DTO.SetModuleCustomNameParameter par)
        {
            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(par.ModuleId, (MyDatacenterModuleType)par.ModuleType, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            return ExecuteWorkflowEx<DTO.SetModuleCustomNameParameter, ReadModel.SetModuleCustomNameResult>(par, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetModuleCustomName", false);
        }

        [HttpPost]
        public ApiResponse<ReadModel.SetModuleLinkedServersResult> PostSetModuleLinkedServers([FromBody]DTO.SetModuleLinkedServersParameter par)
        {
            return ExecuteWorkflowEx<DTO.SetModuleLinkedServersParameter, ReadModel.SetModuleLinkedServersResult>(par, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetModuleLinkedServers", false);
        }


        #region MyDatacenterProjct

        [HttpPost]
        public ApiResponse<ReadModel.PostSetMyDatacenterProjectResult> PostSetMyDatacenterProject([FromBody] DTO.PostSetMyDatacenterProjectParameter par)
        {
            var myValidator = new MyDatacenterValidator(this);
            ApiResponse<ReadModel.PostSetMyDatacenterProjectResult> result = null;

            //launch validator
            myValidator.ValidateProject(par);

            result = ExecuteWorkflowEx<DTO.PostSetMyDatacenterProjectParameter, ReadModel.PostSetMyDatacenterProjectResult>(par, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetMyDatacenterProject", false);
            return result;
        }

        [HttpDelete]
        public ApiResponse<bool> DeleteMyDatacenterProject(int? myDatacenterProjectID)
        {

            if (myDatacenterProjectID.HasValue)
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(myDatacenterProjectID.Value, MyDatacenterModuleType.Project, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<bool>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var param = new DTO.MyDatacenterDeleteProjectParameter()
                {
                    MyDatacenterProjectID = myDatacenterProjectID
                };

                return ExecuteWorkflowEx<DTO.MyDatacenterDeleteProjectParameter, bool>(param, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFDeleteMyDatacenterProject", false);
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_DELETEPROJECT_MISSINGID);
            }
        }

        [HttpDelete]
        public ApiResponse<bool> DeleteMyDatacenterProjectModule(int myDatacenterProjectID, int moduleID, MyDatacenterModuleType moduleTypeID)
        {
            var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

            ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(moduleID, moduleTypeID, UserContext.IDLoginTechnorail.Value);

            if (!checkOwner.Success)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
            }

            DTO.Enums.MyDatacenterModuleType moduleType = (DTO.Enums.MyDatacenterModuleType)moduleTypeID;
            var param = new DTO.MyDatacenterDeleteProjectModuleParameter()
            {
                ProjectID = myDatacenterProjectID,
                ModuleID = moduleID,
                ModuleType = moduleType
            };

            return ExecuteWorkflowEx<DTO.MyDatacenterDeleteProjectModuleParameter, bool>(param, "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFDeleteMyDatacenterProjectModule", false);
        }

        #endregion

        [HttpGet]
        public ApiResponse<ReadModel.MyDatacenterFastRenewModulesDetails> GetMyDatacenterFastRenewModulesDetailsByProjectId(int projectId)
        {
            var response = new ApiResponse<ReadModel.MyDatacenterFastRenewModulesDetails>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
            {
                return response;
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(projectId, MyDatacenterModuleType.Project, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.MyDatacenterFastRenewModulesDetails>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                response.Body = readModel.GetMyDatacenterFastRenewModulesDetails(projectId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.MyDatacenterFastRenewModulesDetails>(MessageCodesMyDatacenter.ERR_MYDC_FASTRENEW_GETMODULES_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.MyDatacenterFastRenewModulesDetails> GetMyDatacenterFastRenewModulesDetailsByModuleId(int moduleTypeId, int moduleId)
        {
            var response = new ApiResponse<ReadModel.MyDatacenterFastRenewModulesDetails>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(moduleId, (MyDatacenterModuleType)moduleTypeId, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                response.Body = readModel.GetMyDatacenterFastRenewModulesDetails((MyDatacenterModuleType)moduleTypeId, moduleId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.MyDatacenterFastRenewModulesDetails>(MessageCodesMyDatacenter.ERR_MYDC_FASTRENEW_GETMODULES_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        #region MailMessages

        [HttpGet]
        public ApiResponse SendMyDatacenterNotificationMultiOrderActivation([FromUri] string multiOrderID)
        {
            var response = new ApiResponse
            {
                Success = false
            };

            var wfParameter = new DTO.MyDatacenterSendActivationNotificationParameters()
            {
                MultiOrderID = multiOrderID
            };

            var workflowResult = ExecuteWorkflowEx<DTO.MyDatacenterSendActivationNotificationParameters, bool>(wfParameter,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSendActivationNotification",
                                                                            false);
            response.Success = workflowResult.Success;

            return response;
        }

        [HttpGet]
        public ApiResponse SendMyDatacenterNotificationOrderUpgradeActivation([FromUri] int orderID)
        {
            var response = new ApiResponse
            {
                Success = false
            };

            var wfParameter = new DTO.MyDatacenterSendOrderUpgradeNotificationParameters()
            {
                OrderID = orderID
            };

            var workflowResult = ExecuteWorkflowEx<DTO.MyDatacenterSendOrderUpgradeNotificationParameters, bool>(wfParameter,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSendOrderUpgradeNotification",
                                                                            false);
            response.Success = workflowResult.Success;

            return response;
    }

        [HttpGet]
        public ApiResponse SendMyDatacenterServiceOfflineNotification([FromUri] int serviceID, [FromUri] DTO.Enums.MyDatacenterModuleType serviceType)
        {
            var response = new ApiResponse
            {
                Success = false
            };

            var wfParameter = new DTO.MyDatacenterSendServiceOfflineNotificationParameters()
            {
                ServiceID = serviceID,
                ServiceType = serviceType
            };

            var workflowResult = ExecuteWorkflowEx<DTO.MyDatacenterSendServiceOfflineNotificationParameters, bool>(wfParameter,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSendServiceOfflineNotification",
                                                                            false);
            response.Success = workflowResult.Success;

            return response;
        }

        #endregion MailMessages

        [HttpGet]
        public ApiResponse RemoveMyDatacenterServerPasswords([FromUri] int serviceID)
        {
            var wfParameter = new DTO.MyDatacenterRemoveServerPasswordsParameters()
            {
                ServiceID = serviceID,
            };

            return ExecuteWorkflowEx<DTO.MyDatacenterRemoveServerPasswordsParameters, bool>(wfParameter,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterRemoveServerPasswords",
                                                                            false);
        }

        [HttpGet]
        public ApiResponse<bool> RemoveMyDatacenterFirewallPasswords([FromUri] int serviceID)
        {
            var wfParameter = new DTO.MyDatacenterRemoveFirewallPasswordsParameters()
            {
                ServiceID = serviceID,
            };

            return ExecuteWorkflowEx<DTO.MyDatacenterRemoveFirewallPasswordsParameters, bool>(wfParameter,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterRemoveFirewallPasswords",
                                                                            false);
        }

        #region Admin Calls

        [HttpPut]
        public ApiResponse SetMyDatacenterServiceOfflineAdmin([FromUri] int serviceID, [FromUri] DTO.Enums.MyDatacenterModuleType serviceType)
        {
            var response = new ApiResponse
            {
                Success = false
            };

            var wfParameter = new DTO.MyDatacenterSendServiceOfflineNotificationParameters()
            {
                ServiceID = serviceID,
                ServiceType = serviceType
            };

            var workflowResult = ExecuteWorkflowEx<DTO.MyDatacenterSendServiceOfflineNotificationParameters, bool>(wfParameter,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSetServiceOffline",
                                                                            false);
            response.Success = workflowResult.Success;

            return response;
        }

        [HttpPut]
        public ApiResponse SetMyDatacenterServiceDisposedAdmin([FromUri] int serviceID, [FromUri] DTO.Enums.MyDatacenterModuleType serviceType)
        {
            var response = new ApiResponse
            {
                Success = false
            };

            var wfParameter = new DTO.MyDatacenterSendServiceOfflineNotificationParameters()
            {
                ServiceID = serviceID,
                ServiceType = serviceType
            };

            var workflowResult = ExecuteWorkflowEx<DTO.MyDatacenterSendServiceOfflineNotificationParameters, bool>(wfParameter,
                                                                            "Aruba.Workflow.ArubaWF.DcServices",
                                                                            "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMyDatacenterSetServiceDisposed",
                                                                            false);
            response.Success = workflowResult.Success;

            return response;
        }

        #endregion Admin Calls
    }
}
