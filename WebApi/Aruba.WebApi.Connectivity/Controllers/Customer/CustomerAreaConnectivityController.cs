using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel.Cache;
using Aruba.WebApi.Connectivity.Controllers.Customer.Validators;
using Aruba.Business.ReadModel.Cache;

namespace Aruba.WebApi.Cloud.Controllers.Customer
{
    public class CustomerAreaConnectivityController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CustomerConnectivityServiceResult> GetServices([FromUri] DTO.CustomerConnectivityServiceParameters parameters)
        {
            ApiResponse<ReadModel.CustomerConnectivityServiceResult> response;

            try
            {
                var readModel = new CONNECTIVITY_ReadModelInterface(UserContext);
                ConnectivityServiceCacheInput cacheParameters = new ConnectivityServiceCacheInput
                {
                    LoginId = UserContext.IDLoginTechnorail.Value,
                    ConnectivityStatusIds = parameters.ConnectivityStatusIds,
                    SortBy = parameters.SortBy,
                    SortMode = parameters.SortMode,
                    CurrentPage = parameters.CurrentPage,                    
                    PageSize = parameters.PageSize,
                };
                ConnectivityServiceCacheManager connectivityCacheService = new ConnectivityServiceCacheManager(cacheParameters);
                var result = connectivityCacheService.GetConnectivityServices(readModel.GetCustomerFiberServices);

                response = new ApiResponse<ReadModel.CustomerConnectivityServiceResult>()
                {
                    Success = true,
                    Body =  result
                };
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.CustomerConnectivityServiceResult>(
                        MessageCodesConnectivity.ERR_CONNECTIVITY_CUSTOMER_GETSERVICES_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerConnectivityServiceDetails> GetService(int serviceId, ServiceTypes serviceType)
        {
            ApiResponse<ReadModel.CustomerConnectivityServiceDetails> response = new ApiResponse<ReadModel.CustomerConnectivityServiceDetails>()
            {
                Success = false
            };

            try
            {
                string ownerLogin = UserContext.UserName;
                if (IsAdmin)
                {
                    var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                    FiberService fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
                    ownerLogin = fiberService.Login;
                }

                CustomerConnectivityServiceDetails customerConnectivityService = null;
                var connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
                customerConnectivityService = connectivityReadModelInterface.GetFiberService(ownerLogin, serviceId, Helper.GetApiRequest().ClientIP);

                if (customerConnectivityService == null)
                    throw new UnauthorizedAccessException();

                response.Body = customerConnectivityService;
                response.Success = true;
            }
            catch (UnauthorizedAccessException ex)
            {
                return new ApiResponse<ReadModel.CustomerConnectivityServiceDetails>(MessageCodeAuth.ACCESS_FORBIDDEN)
                {
                    ExceptionMessage = ex.ToString(),
                };
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.CustomerConnectivityServiceDetails>(
                        MessageCodesConnectivity.ERR_CONNECTIVITY_CUSTOMER_GETSERVICE_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<bool> SendMigrationCode([FromBody]int serviceId)
        {
            return ExecuteWorkflow<DTO.SendMailForConnectivityProvideMigrationCodeRequest, bool>(
                new DTO.SendMailForConnectivityProvideMigrationCodeRequest
                {
                    Login = UserContext.UserName,
                    ServiceId = serviceId,
                    AddressIp = Helper.GetApiRequest().ClientIP
                });
        }
    }
}
