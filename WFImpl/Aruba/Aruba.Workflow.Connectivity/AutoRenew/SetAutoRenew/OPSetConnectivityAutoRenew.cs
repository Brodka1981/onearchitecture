using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSetConnectivityAutoRenew : OperationBase<DTO.SetConnectivityAutoRenewParameter, ReadModel.SetConnectivityAutoRenewResult, NullWorkflowOperationValidator<DTO.SetConnectivityAutoRenewParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetConnectivityAutoRenew(DTO.SetConnectivityAutoRenewParameter parameter) : base(parameter) { }

        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private ReadModel.FiberService service;
        private ReadModel.LoginInfo loginInfo;

        public override void Run()
        {
            Result = new ReadModel.SetConnectivityAutoRenewResult()
            {
                ConnectivityType = ReadModel.Enums.ConnectivityType.Fiber,
                Success = false,
                ServiceId = Parameter.ServiceId
            };

            try
            {
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

                SetContext();

                UpdateServiceData(); // actually not needed, left only for legacy reasons

                if (Parameter.EnableAutoRenew.HasValue && (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated || Parameter.EnableAutoRenew == false)) // if service is deactivated then automatic payment device can be only disabled
                {
                    UpdateAutoPayDevice(); // enable or disable device used for automatic payments
                }

                Result.Success = true;
                Result.Login = loginInfo.Login;
                Result.SendMail = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_SETAUTORENEW_OPERATIONFAILURE, ex);
            }
        }

        private void SetContext()
        {
            service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBER_AUTORENEW_SERVICE_NOTFOUND.AddPar(Parameter.ServiceId));
            }

            loginInfo = technoCustReadModelInterface.GetLoginByLoginId(service.LoginID);
        }

        private void UpdateServiceData()
        {
            int? frequencyToSet = (Parameter.EnableAutoRenew ?? false) && service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated ? Parameter.Frequency : (int?)null;
            deliveryModelInterface.SetFiberServiceAutoRenewFrequency(Parameter.ServiceId, frequencyToSet);
        }

        private void UpdateAutoPayDevice()
        {
            using (var serviceHelper = new Services.AutoRenew.AutoRenewServiceHelper())
            {
                var resultCba = serviceHelper.SetOrUpdateServiceCardCba(
                    companyId: 1,
                    productType: (int)DTO.Enums.ProductFamily.Connectivity,
                    serviceType: (int)DTO.Enums.ServiceType.Fiber,
                    serviceId: Parameter.ServiceId,
                    quantity: 0,
                    deviceId: Parameter.DeviceId.Value,
                    deviceType: (int)Parameter.DeviceType,
                    skipNotifyEmail: false,
                    ipAddress: ClientIP,
                    userOperator: null,
                    userLogin: loginInfo.Login,
                    enabled: Parameter.EnableAutoRenew.Value,
                    newDeviceAdded: Parameter.IsNewDevice
                );

                if (!resultCba.Success)
                {
                    switch (resultCba.ResultCode)
                    {
                        case -4:
                            throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_PUTAUTOMATICRENEWAL_EXPIRE_DATE_OUT_OF_RANGE, resultCba.ResultMessage);

                        case -25:
                            //No error: Card Just Set
                            break;

                        default:
                            throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED, $"{resultCba.ResultMessage} ResultCode: {resultCba.ResultCode}");
                    }
                }
            }
        }

        public override void Reverse()
        {
        }
    }
}