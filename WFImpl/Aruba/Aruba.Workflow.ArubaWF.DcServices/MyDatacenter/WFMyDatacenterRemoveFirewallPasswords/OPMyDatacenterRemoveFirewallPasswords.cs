using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Configuration;
using System.Net;
using DTO = Aruba.Business.DTO;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    internal class OPMyDatacenterRemoveFirewallPasswords : OperationBase<DTO.MyDatacenterRemoveFirewallPasswordsParameters, bool, NullWorkflowOperationValidator<DTO.MyDatacenterRemoveFirewallPasswordsParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly int ServiceID;

        public OPMyDatacenterRemoveFirewallPasswords(DTO.MyDatacenterRemoveFirewallPasswordsParameters parameter) : base(parameter)
        {
            ServiceID = parameter.ServiceID;
        }

        public override void Run()
        {
            var serviceManager = new ServiceManager();
            var cerberoSecClient = serviceManager.GetCerberoSecService();

            var cerberoAuth = new ServiceReferences.CerberoSecService.CerberoAuthorization
            {
                CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUserName"],
                CerberoKey = ConfigurationManager.AppSettings["CerberoSecUserPassword"]
            };

            var servicePasswordsReq = cerberoSecClient.GetServicePasswordAruba(new ServiceReferences.CerberoSecService.GetServicePasswordRequest
            {
                Authorization = cerberoAuth,
                Data = new ServiceReferences.CerberoSecService.GetServicePasswordRequestData
                {
                    externalServiceID = ServiceID,
                    ServiceTypeID = (int)CerberoServiceType.DedicatedServerFirewall
                },
                IPRequest = "127.0.0.1"
            });

            if (servicePasswordsReq.ResponseResult.Success) 
            {
                //passwords found! Cycling and deleting all
                var serverPasswords = servicePasswordsReq.ResponseData.ServicePassword;

                foreach (var password in serverPasswords)
                {
                    var deleteParameters = new ServiceReferences.CerberoSecService.DeleteServiceRequest
                    {
                        Authorization = cerberoAuth,
                        IPRequest = "127.0.0.1",
                        CompanyId = 1,
                        deletionType = ServiceReferences.CerberoSecService.DeletionType.Physical,
                        ExternalServiceID = ServiceID,
                        PasswordTypeID = password.passwordType,
                        ServiceTypeID = (int)CerberoServiceType.DedicatedServerFirewall
                    };

                    var test = JsonSerializer.ObjectToString(deleteParameters);
                    try
                    {
                        //var deletePasswordReq = cerberoSecClient.DeleteService(deleteParameters);
                        var deletePasswordReq = cerberoSecClient.DeleteServiceAsync(deleteParameters).Result;

                        if (!deletePasswordReq.ResponseResult.Success)
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVER_DELETE_PASSWORD_REMOTEERROR.AddPar(ServiceID, deletePasswordReq.ResponseResult.Success, deletePasswordReq.ResponseResult.Message));
                        }
                    }
                    catch(Exception ex)
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVER_DELETE_PASSWORD.AddPar(ServiceID), ex);
                    }
                }
            }
            else
            {
                if(servicePasswordsReq.ResponseResult.Message != "List ServicePassword is empty")
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVER_DELETE_PASSWORD_REMOTEERROR.AddPar(ServiceID, servicePasswordsReq.ResponseResult.Success, servicePasswordsReq.ResponseResult.Message));
                }
            }

            Result = true;
        }

        public override void Reverse()
        {
        }
    }
}
