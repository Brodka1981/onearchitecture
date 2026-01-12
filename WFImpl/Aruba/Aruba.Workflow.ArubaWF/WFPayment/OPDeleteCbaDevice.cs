using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using System.ServiceModel;

using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPDeleteCbaDevice : OperationBase<DeleteDeviceInternal, bool, NullWorkflowOperationValidator<DeleteDeviceInternal>>
    {
        public override bool CanReverse
        { get { return false; } }
        public override bool CanRetry
        { get { return true; } }

        public OPDeleteCbaDevice(DeleteDeviceInternal parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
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

                ServiceReferences.CBA_ServiceReference.Device? device = null;
                ServiceReferences.CBA_ServiceReference.Provider? provider = null;

                if (this.Parameter.DeviceType == DTO.Enums.DeviceType.CreditCard && devices.Cards != null)
                {
                    var currentDevice = devices.Cards.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        device = (ServiceReferences.CBA_ServiceReference.Device)currentDevice.Device;
                        provider = (ServiceReferences.CBA_ServiceReference.Provider)currentDevice.Provider;
                    }
                }
                else if (this.Parameter.DeviceType == DTO.Enums.DeviceType.Ingenico && devices.IngenicoTokens != null)
                {
                    var currentDevice = devices.IngenicoTokens.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        device = (ServiceReferences.CBA_ServiceReference.Device)currentDevice.Device;
                        provider = (ServiceReferences.CBA_ServiceReference.Provider)currentDevice.Provider;
                    }
                }
                else if (this.Parameter.DeviceType == DTO.Enums.DeviceType.PayPal && devices.PayPalAgreements != null)
                {
                    var currentDevice = devices.PayPalAgreements.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        device = (ServiceReferences.CBA_ServiceReference.Device)currentDevice.Device;
                        provider = (ServiceReferences.CBA_ServiceReference.Provider)currentDevice.Provider;
                    }
                }
                else if (this.Parameter.DeviceType == DTO.Enums.DeviceType.Sdd && devices.Mandates != null)
                {
                    var currentDevice = devices.Mandates.SingleOrDefault(c => c.ID == this.Parameter.DeviceId);
                    if (currentDevice != null)
                    {
                        device = (ServiceReferences.CBA_ServiceReference.Device)currentDevice.Device;
                        provider = (ServiceReferences.CBA_ServiceReference.Provider)currentDevice.Provider;
                    }
                }

                if (device == null || provider == null)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_GETDEVICEPROVIDER_FAILED);
                }

                var cba_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode);
                if (cba_CompanyId == null)
                {
                    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                }

                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();
                var deleteDevice_Request = new ServiceReferences.CBA_ServiceReference.DeleteDevice_Request
                {
                    Company_ID = cba_CompanyId.Value,
                    User_IPAddress = this.ClientIP,
                    User_Login = this.ContextUserName,
                    UserType_ID = 0,
                    User_Password = this.Parameter.CerberoToken,
                    Request_Data = new ServiceReferences.CBA_ServiceReference.DeleteDevice_RequestData()
                    {
                        Device_ID = this.Parameter.DeviceId,
                        Device = device.Value,
                        Provider = provider.Value
                    }
                };

                var deleteCard_Response = cba_ServiceClient.DeleteDevice(deleteDevice_Request);
                if (!deleteCard_Response.Result_Data.Success)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_CBA_DELETEDEVICE_FAILED);
                }

                this.Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (FaultException)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_CBA_DELETECARD_FAILED);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_DELETECREDITCARD_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}