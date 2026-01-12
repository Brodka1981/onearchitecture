using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.DcService.Controllers
{
    public class DedicatedServerFirewallController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<ReadModel.DedicatedServerFirewallDetailsInfo> GetFirewallDetail(int idFirewall)
        {
            var response = new ApiResponse<ReadModel.DedicatedServerFirewallDetailsInfo>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                ReadModel.CheckMyDatacenterOwnerResult checkOwner = readModel.CheckMyDatacenterServicesOwner(idFirewall, ReadModel.Enums.MyDatacenterModuleType.Firewall, UserContext.IDLoginTechnorail.Value);

                if (!checkOwner.Success)
                {
                    return new ApiResponse<ReadModel.DedicatedServerFirewallDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(checkOwner.ErrorModule.ModuleId, checkOwner.ErrorModule.ModuleType));
                }

                var firewallDetail = readModel.GetDedicatedServerFirewallDetails(idFirewall);
                firewallDetail.MonthlyUnitPrice = readModel.CalculateServicePrice(idFirewall, ReadModel.Enums.MyDatacenterModuleType.Firewall, 1);

                if(firewallDetail == null)
                {
                    return new ApiResponse<ReadModel.DedicatedServerFirewallDetailsInfo>(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(idFirewall, ReadModel.Enums.MyDatacenterModuleType.Firewall));
                }

                response.Body = firewallDetail;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.DedicatedServerFirewallDetailsInfo>(MessageCodesDedicatedServer.ERR_DEDICATEDSERVER_GETSERVERDETAIL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}