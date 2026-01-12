using System.Collections.Generic;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel;
using System;
using Aruba.Business.DTO;
using System.Linq;
using Aruba.WebApi.DcService.Controllers.Order;

namespace Aruba.WebApi.DcService.Controllers.Housing
{
    public class HousingController : ApiControllerBase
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

            //    var results = readModel.IsRenewable(serverId, ServiceTypes.Housing);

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

        public ApiResponse<ReadModel.HousingInfoResult> GetServers(string serverName = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.HousingInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                response.Body = readModel.GetListHousing(UserContext.UserName, serverName, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.HousingInfoResult>(MessageCodesHousing.ERR_HOUSING_GETHOUSINGSERVERS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.HousingDetailsInfo> GetServerDetails(int serverId)
        {
            var response = new ApiResponse<ReadModel.HousingDetailsInfo>
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var commReadModel = new COMM_ReadModelInterface(UserContext);

                var result = readModel.GetHousingDetails(serverId, IsCustomer ? UserContext.IDAnagraficaTechnorail : null);
                if (result == null)
                {
                    response.SetMessageCode(MessageCodesHousing.ERR_HOUSING_GETHOUSINGDETAIL_INACTIVE.AddPar(serverId));
                }
                else
                {
                    result.MonthlyUnitPrice = readModel.CalculateServicePrice(result, ReadModel.Enums.MyDatacenterModuleType.Housing, 1);

                    if (serverId < 3590) //Old cart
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
                        string rootProduct;

                        var prodList = result.Attributes.Select(a => a.ProductCode).ToList();
                        //Get catalog to find Root product
                        var catalog = commReadModel.GetCatalog(null, "Aruba", "DED-SRV", false, prodList, result.PriceListCode);
                        rootProduct = prodList.FirstOrDefault(p => catalog.CatalogRules.Any(c => c.ProductACode == p && c.RuleTypeID == 1));

                        if (rootProduct == null)
                        {
                            result.RenewAsIs = true;
                        }
                        else
                        {
                            //test if the order must be renew As Is
                            //Test validation 
                            var orderMapped = commReadModel.MapServerDetailToOrderRenew(rootProduct, result.Attributes);
                            var validator = new PostOrderDedicatedServersValidator(this);

                            try
                            {
                                validator.Validate(orderMapped, result.Attributes);
                                result.RenewAsIs = false;

                                foreach (var prod in result.Attributes)
                                {
                                    if (!catalog.Products.Any(p => p.ProductCode == prod.ProductCode))
                                    {
                                        result.RenewAsIs = true;
                                        break;
                                    }
                                }        
                            }
                            catch
                            {
                                result.RenewAsIs = true;
                            }
                        }
                    }

                    response.Success = true;
                    response.Body = result;

                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.HousingDetailsInfo>(MessageCodesHousing.ERR_HOUSING_GETHOUSINGDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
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

                var housingDetail = tReadModel.GetHousingDetails(rebootParams.ServerId);
                List<int> articlesId = tReadModel.GetHousingServerArticles(rebootParams.ServerId);

                if (!UserContext.IDAnagraficaTechnorail.HasValue || !tReadModel.IsOwnerOfHousing(rebootParams.ServerId, UserContext.IDAnagraficaTechnorail.Value))
                    return new ApiResponse<bool>(MessageCodesHousing.ERR_REBOOT_SERVER_NOT_BELONGS_TO_CUSTOMER);

                if (cReadModel.IsManagedServer(articlesId))
                    return new ApiResponse<bool>(MessageCodesHousing.ERR_REBOOT_SERVER_IS_MANAGED);

                if (cReadModel.IsWebMatrixServer(articlesId))
                    return new ApiResponse<bool>(MessageCodesHousing.ERR_REBOOT_SERVER_IS_WEBMATIX);

                if (!tReadModel.IsHousingServerOnline(rebootParams.ServerId))
                    return new ApiResponse<bool>(MessageCodesHousing.ERR_REBOOT_SERVER_IS_OFFLINE);

                if (tReadModel.IsServerRestarting(rebootParams.ServerId, 0))
                    return new ApiResponse<bool>(MessageCodesHousing.ERR_REBOOT_SERVER_IS_REBOOTING);

                if (housingDetail != null && housingDetail.DateOffLine?.Date < DateTime.Now.Date)
                    return new ApiResponse<bool>(MessageCodesHousing.ERR_REBOOT_SERVER_SERVICE_EXPIRED);

                response.Success = true;
                response.Body = true;

                if (!rebootParams.CheckOnly)
                    tReadModel.AddRestartRequest(rebootParams.ServerId, 0, Helper.GetApiRequest().ClientIP, UserContext.UserName);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesHousing.ERR_REBOOT_SERVER_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}