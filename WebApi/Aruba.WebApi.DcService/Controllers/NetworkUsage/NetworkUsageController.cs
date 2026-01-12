using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.DTO.TECHNORAIL.NetworkUsage;
using Aruba.Business.ReadModel.NETUSG;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.DcService.Controllers.NetworkUsage.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;

namespace Aruba.WebApi.DcService.Controllers.NetworkUsage
{
    public class NetworkUsageController : ApiControllerBase
    {
        public ApiResponse<NetworkUsageStatistics> GetNetworkUsageStatistics([FromUri] GetNetworkUsageStatisticsParameter parameter)
        {
            var response = new ApiResponse<NetworkUsageStatistics>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var validator = new GetNetworkUsageStatisticsValidator(this);
                validator.Validate(parameter);

                var technoServReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var netUsgReadModel = new NETUSG_ReadModelInterface(UserContext);

                var serverDetails = technoServReadModel.GetServerNameAndOwner(parameter.ServerId, parameter.ServiceType, parameter.From, parameter.To);

                if (IsCustomer && !string.Equals(serverDetails.Item2, UserContext.UserName, StringComparison.OrdinalIgnoreCase))
                    throw new WorkflowOperationException(MessageCodesNetworkUsage.VLD_NETWORKUSAGE_CURRENT_USER_IS_NOT_SERVER_OWNER);

                NetworkUsageStatistics statistics = netUsgReadModel.GetNetworkUsageStatistics(
                    new GetSwitchNetworkUsageStatisticsParameter
                    {
                        ServerName = serverDetails.Item1,
                        ServiceType = parameter.ServiceType,
                        From = parameter.From,
                        To = parameter.To,
                        Density = parameter.Density,
                        DataType = parameter.DataType
                    });


                response.Body = statistics;
                response.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesNetworkUsage.ERR_NETWORKUSAGE_GETNETWORKUSAGESTATISTICS_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }

            return response;
        }
    }
}
