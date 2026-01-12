using Aruba.ServiceReferences;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Cloud.Common;
using WsAdmin = Aruba.ServiceReferences.WsAdminService;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Interfaces;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud.WFUtils
{
    public class OPGetCloudInfo : OperationBase<DTO.GetCloudInfoRequest, ReadModel.CloudInfoResponse, NullWorkflowOperationValidator<DTO.GetCloudInfoRequest>>
    {
        private TECHNO_CLOUD_ReadModelInterface technoCloudReadModelInterface;

        public OPGetCloudInfo(DTO.GetCloudInfoRequest parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { /* Nothing to do... */ }

        public override void Run()
        {            
            var request = this.Parameter;
            var res = new ReadModel.CloudInfoResponse();
            technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);                      
            var serviceManager = new ServiceManager();
            var getCustomerRequest = new GetCustomerRequest();
            
            if (!string.IsNullOrEmpty(request.VirtualMachineUniqueName))
            {
                //Get ServerInformations using WsAdmin (using Aruba Auth)
                using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(CloudConfig.ArubaCompanyId))
                {
                    var wsAdminRequest = new WsAdmin.GetServerInformationsRequest();
                    wsAdminRequest.VirtualMachineUniqueName = request.VirtualMachineUniqueName;

                    var serverInformationsResponse = wsAdmin.GetServerInformations(wsAdminRequest);
                    if (serverInformationsResponse.Success)
                    {
                        if (serverInformationsResponse.Value == null)
                        {
                            throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN_NULL_VALUE);
                        }
                        else
                        {
                            var serverInformations = serverInformationsResponse.Value;
                            res.VirtualMachineStatus = serverInformations.VirtualMachineStatus.ToString("g");
                            res.CloudUserStatus = serverInformations.UserStatus.ToString("g");

                            getCustomerRequest.CompanyID = serverInformations.CompanyID;
                            getCustomerRequest.CompanyPrefixCode = serverInformations.CompanyPrefixCode;
                            getCustomerRequest.UserID = serverInformations.UserID;
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN.AddPar("GetServerInformations", serverInformationsResponse.ResultMessage));
                    }
                }
            }
            else if (request.UserID > 0)
            {
                using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(CloudConfig.ArubaCompanyId))
                {
                    var getUserResponse = wsAdmin.GetUserById(request.UserID);
                    if (getUserResponse.Success)
                    {
                        if (getUserResponse.Value == null)
                        {
                            throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN_NULL_VALUE);
                        }
                        else
                        {
                            var user = getUserResponse.Value;

                            res.CloudUserStatus = user.Status.ToString("g");
                            getCustomerRequest.CompanyID = user.CompanyId;
                            getCustomerRequest.CompanyPrefixCode = CloudHelper.GetCompanyPrefixCodeByUsername(user.Username);
                            getCustomerRequest.UserID = user.UserId;
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN.AddPar("GetUserById", getUserResponse.ResultMessage));
                    }
                }
            }
            else
            {
                using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(CloudConfig.ArubaCompanyId))
                {
                    var getUserResponse = wsAdmin.GetUserByUserName(request.Username);
                    if (getUserResponse.Success)
                    {
                        if (getUserResponse.Value == null)
                        {
                            throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN_NULL_VALUE);
                        }
                        else
                        {
                            var user = getUserResponse.Value;

                            res.CloudUserStatus = user.Status.ToString("g");
                            getCustomerRequest.CompanyID = user.CompanyId;
                            getCustomerRequest.CompanyPrefixCode = CloudHelper.GetCompanyPrefixCodeByUsername(user.Username);
                            getCustomerRequest.UserID = user.UserId;
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_WSADMIN.AddPar("GetUserById", getUserResponse.ResultMessage));
                    }
                }
            }

            //Get Customer Info
            var customerProvider = GetCustomerProvider(getCustomerRequest.CompanyPrefixCode);
            var customerInfo = customerProvider.GetCustomer(getCustomerRequest);
            res.CountryCode = customerInfo.ContactData.CountryCode;
            res.isReseller = customerProvider.IsReseller();

            Result = res;
        }

        private ICustomerProvider GetCustomerProvider(string companyPrefixCode)
        {
            //If config has an external service URL for that company ID get customer info from WS
            var endPointUrl = CloudConfig.GetCustomerProviderEndPoint(companyPrefixCode);
            if (!string.IsNullOrEmpty(endPointUrl))
            {
                var companyEndPointUrl = endPointUrl;
                return new ServiceCustomerProvider(companyEndPointUrl, this.UserContext);
            }
            //Else get customer info from Technorail 
            return new TechnorailCustomerProvider(this.UserContext);            
        }
    }
}
