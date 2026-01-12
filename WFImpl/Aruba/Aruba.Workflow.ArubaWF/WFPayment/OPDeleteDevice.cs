using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Linq;
using AddebitiService = Aruba.ServiceReferences.AddebitiService;

using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPDeleteDevice : OperationBase<DeleteDeviceInternal, bool, NullWorkflowOperationValidator<DeleteDeviceInternal>>
    {
        public override bool CanReverse
        { get { return false; } }

        public override bool CanRetry
        { get { return true; } }

        public OPDeleteDevice(DeleteDeviceInternal parameter) : base(parameter)
        {
        }

        private readonly ServiceManager serviceManager = new ServiceManager();
        private DeviceToDelete deviceToDelete;

        public override void Run()
        {
            PrepareDeviceToDelete();

            ProcessDeleteDevice();
        }

        public override void Reverse()
        {
        }

        private void PrepareDeviceToDelete()
        {
            try
            {
                var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
                var request = new ServiceReferences.CBASEC_ServiceReference.GetDevices_Request
                {
                    Company_ID = UserContext.CompanyID,
                    Correlation_ID = new Guid(),
                    UserType_ID = 0,
                    User_IPAddress = this.ClientIP,
                    User_Login = UserContext.UserName
                };
                var devices = cba.GetDevices(request);

                if (!devices.Result_Data.Success)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_CBA_GETCARDS_FAILED);
                }

                if (this.Parameter.DeviceType == DTO.Enums.DeviceType.CreditCard && devices.Cards != null)
                {
                    var currentDevice = devices.Cards.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        deviceToDelete = new DeviceToDelete(currentDevice.ID, (int)currentDevice.Provider);
                    }
                }
                else if (this.Parameter.DeviceType == DTO.Enums.DeviceType.Ingenico && devices.IngenicoTokens != null)
                {
                    var currentDevice = devices.IngenicoTokens.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        deviceToDelete = new DeviceToDelete(currentDevice.ID, (int)currentDevice.Provider);
                    }
                }
                else if (this.Parameter.DeviceType == DTO.Enums.DeviceType.PayPal && devices.PayPalAgreements != null)
                {
                    var currentDevice = devices.PayPalAgreements.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        deviceToDelete = new DeviceToDelete(currentDevice.ID, (int)currentDevice.Provider);
                    }
                }
                else if (this.Parameter.DeviceType == DTO.Enums.DeviceType.Sdd && devices.Mandates != null)
                {
                    var currentDevice = devices.Mandates.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        deviceToDelete = new DeviceToDelete(currentDevice.ID, (int)currentDevice.Provider);
                    }
                }

                if (!CanBeDelete)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_DELETEDEVICE_INVALIDCBADEVICE.AddPar(Parameter.DeviceId, Parameter.DeviceType, deviceToDelete?.DeviceId, deviceToDelete?.DeviceTypeId));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_DELETEDEVICE_PREPAREDEVICEFAILED)
                {
                    SystemException = e
                };
            }
        }

        private void ProcessDeleteDevice()
        {
            try
            {
                using (AddebitiService.AddebitiSoapClient addebitiService = serviceManager.GetAddebitiService())
                {
                    var result = addebitiService.CBADeleteCard(
                        UserContext.UserName,
                        Parameter.CerberoToken,
                        UserContext.CompanyID,
                        0,
                        deviceToDelete.DeviceTypeId,
                        deviceToDelete.DeviceId,
                        Parameter.AddressIp
                        );

                    if (!result.Success)
                    {
                        throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_DELETEDEVICE_ADDEBITIPROCESSFAILED.AddPar(result.ResultCode, result.ResultMessage));
                    }

                    Result = true;
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_DELETEDEVICE_FAILED.AddPar(Parameter.DeviceId, Parameter.DeviceType))
                {
                    SystemException = e
                };
            }
        }

        public bool CanBeDelete => deviceToDelete != null && deviceToDelete.IsValid;

        private class DeviceToDelete
        {
            public int DeviceId { get; set; }
            public int DeviceTypeId { get; set; }

            public DeviceToDelete(int deviceId, int deviceTypeId)
            {
                DeviceId = deviceId;
                DeviceTypeId = deviceTypeId;
            }

            public bool IsValid => DeviceTypeId > 0 && DeviceTypeId > 0;
        }
    }
}