using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.AutoRenew;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPReplaceDevicePayment : OperationBase<DTO.ReplaceDevicePaymentInternal, bool, NullWorkflowOperationValidator<DTO.ReplaceDevicePaymentInternal>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private bool IsReplaceToSDDFromOtherType;

        private List<int> FiberIds = new List<int>();

        public OPReplaceDevicePayment(DTO.ReplaceDevicePaymentInternal parameter) : base(parameter) { }       

        public override void Run()
        {
            try
            {
                CheckDevices();

                ServiceReferences.AddebitiService.WebServiceResultOfBoolean result;
                using (var serviceHelper = new AutoRenewServiceHelper())
                {
                    if (IsReplaceToSDDFromOtherType)
                    {
                        FiberIds.ForEach(serviceId =>
                        {
                             result = serviceHelper.SetOrUpdateServiceCardCba(
                                Parameter.Company.Value,
                                (int)DTO.Enums.ProductFamily.Connectivity,
                                (int)DTO.Enums.ServiceType.Fiber,
                                serviceId,
                                0,                                                                
                                Parameter.DestinationDeviceId,
                                (int)Parameter.DestinationDeviceType,
                                false,
                                Parameter.AddressIp,
                                null,
                                Parameter.UserLogin,
                                true,
                                Parameter.IsNewDestinationDevice);

                            if (!result.Success)
                            {
                                switch (result.ResultCode)
                                {
                                    case -4:
                                        throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_PUTAUTOMATICRENEWAL_EXPIRE_DATE_OUT_OF_RANGE)
                                        {
                                            SystemException = new Exception(result.ResultMessage)
                                        };
                                    case -25:                                       
                                        break;
                                    default:
                                        throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                                        {
                                            SystemException = new Exception(string.Format(result.ResultMessage + " ResultCode: {0}", result.ResultMessage))
                                        };
                                }
                            }
                        });
                        
                    }
                    else
                    {
                        result = serviceHelper.ChangeServiceCardCba(Parameter.UserLogin,
                                Parameter.Company.Value,
                                (int)Parameter.UserType,
                                (int)Parameter.SourceDeviceType,
                                Parameter.SourceDeviceId,
                                (int)Parameter.DestinationDeviceType,
                                Parameter.DestinationDeviceId,
                                Parameter.AddressIp,
                                Parameter.IsNewDestinationDevice);

                        if (!result.Success)
                        {
                            throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_REPLACEDEVICEPAYMENT_CHANGE_FAILED)
                            {
                                SystemException = new Exception(string.Format(result.ResultMessage + " ResultCode: {0}", result.ResultMessage))
                            };

                        }
                    }
                }

                Result = true;               
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Result = false;
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_REPLACEDEVICEPAYMENT_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        private void CheckDevices()
        {
            if (Parameter.SourceDeviceType != DTO.Enums.DeviceType.Sdd && Parameter.DestinationDeviceType == DTO.Enums.DeviceType.Sdd)
            {
                IsReplaceToSDDFromOtherType = true;
                var technoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                
                FiberIds = technoReadModelInterface.GetCustomerDeviceServices(Parameter.SourceDeviceId, (ReadModel.Enums.DeviceType)Parameter.SourceDeviceType)
                    .Where(s => s.ServiceType == ReadModel.Enums.ServiceType.Fiber)
                    .Select(s => s.ServiceId)
                    .ToList();
            }       
        }

        public override void Reverse()
        {

        }
    }
}
