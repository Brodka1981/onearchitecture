using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.NetworkProvisioningParameters
{
    public class NetworkProvisioningParametersController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.FiberServiceKit>> GetKits()
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceKit>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceKits();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_NETWORKPROVISIONINGPARAMETERS_GETKITS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.FiberServiceProfile>> GetProfiles()
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceProfile>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceProfiles();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_NETWORKPROVISIONINGPARAMETERS_GETPROFILES_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
    }
}
