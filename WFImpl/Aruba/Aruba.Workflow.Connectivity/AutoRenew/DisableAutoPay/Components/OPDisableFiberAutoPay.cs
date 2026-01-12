using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AddebitiService;
using Aruba.Workflow.Services.AutoRenew;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPDisableFiberAutoPay : OperationBase<DTO.DisableFiberAutoPayRequest, ReadModel.DisableFiberAutoPayResult, NullWorkflowOperationValidator<DTO.DisableFiberAutoPayRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        
        public OPDisableFiberAutoPay(DTO.DisableFiberAutoPayRequest parameter) : base(parameter) { }

        private TECHNO_SERV_ModelInterface technoServModelInterface;

        private ReadModel.FiberService service;

        public override void Run()
        {
            technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                ReadModel.FiberAutoRenewInfo autoRenewInfo = technoServReadModelInterface.GetFiberInfoAutoRenew(service.ServiceID);
                if (autoRenewInfo?.Enabled == true)
                {
                    DisableAutoPayDevice();

                    if (Parameter.IsRevoked)
                    {
                        NotifyCustomer();
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_DISABLEAUTOPAY_OPERATIONFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }

        public void DisableAutoPayDevice()
        {
            try
            {
                DisableAutoPayDeviceAddebiti();
            }
            catch
            {
                DisableAutoPayDeviceFallback();
                throw;
            }
        }

        public void DisableAutoPayDeviceAddebiti()
        {
            using (var serviceHelper = new AutoRenewServiceHelper())
            {
                int loginUserType = 0;

                WebServiceResultOfBoolean deleteServiceCardResult = serviceHelper.DeleteServiceCardCba(
                    userLogin: service.Login,
                    company: UserContext.CompanyID,
                    userType: loginUserType,
                    serviceType: (int)DTO.Enums.ServiceType.Fiber,
                    serviceId: service.ServiceID,
                    ipAddress: ClientIP,
                    operatorUser: Parameter.Operator ?? UserContext.UserName
                );

                if (!deleteServiceCardResult.Success) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTORENEW_DISABLEAUTOPAY_ADDEBITIERROR.AddPar(deleteServiceCardResult.ResultCode, deleteServiceCardResult.ResultMessage));
            }
        }

        public void DisableAutoPayDeviceFallback()
        {
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated || Parameter.IsRevoked) return;
            
            try
            {
                technoServModelInterface.DisableFiberAutoPayDevice(service.ServiceID);
            }
            catch { }
        }

        private void NotifyCustomer()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberAutoPayDisableToCustomer", new DTO.FiberAutoPayDisableCustomerNotification
            {
                ServiceId = service.ServiceID,
                EventId = Guid.NewGuid().ToString()
            });
        }
    }
}
