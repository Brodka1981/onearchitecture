using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Customer
{
    public class FiberCustomerController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberCustomerInfo> GetCustomerInfo(string login)
        {
            if (string.IsNullOrWhiteSpace(login) || IsCustomer && !login.Equals(UserContext.UserName)) return new ApiResponse<ReadModel.FiberCustomerInfo> { Body = null, Success = true };

            var response = new ApiResponse<ReadModel.FiberCustomerInfo>();
            try
            {
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);

                int? customerId = technoCustReadModelInterface.GetAnagrficaIDByLogin(login);
                if (customerId.HasValue)
                {
                    response.Body = new ReadModel.FiberCustomerInfo
                    {
                        CustomerFlags = deliveryReadModel.GetFiberServiceCustomerFlags(customerId: customerId.Value)
                    };
                }

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_CUSTOMER_GETCUSTOMERINFO_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}