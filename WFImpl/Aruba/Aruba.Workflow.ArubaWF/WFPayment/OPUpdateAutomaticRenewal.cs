using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.AutoRenew;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPUpdateAutomaticRenewal : OperationBase<DTO.AutomaticRenewal, bool, NullWorkflowOperationValidator<DTO.AutomaticRenewal>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateAutomaticRenewal(DTO.AutomaticRenewal parameter) : base(parameter) { }       

        public override void Run()
        {
            try
            {
                ServiceReferences.AddebitiService.WebServiceResultOfBoolean result;
                using (var serviceHelper = new AutoRenewServiceHelper())
                {
                    if (Parameter.Enable)
                    {
                        result = serviceHelper.SetServiceCardCba(Parameter.Company.Value,
                            (int)Parameter.ProductFamily,
                            (int)Parameter.ServiceType,
                            Parameter.ServiceId,
                            Parameter.Quantity,
                            Parameter.DeviceId,
                            (int)Parameter.DeviceType,
                            Parameter.SkipNotifyMail,
                            Parameter.AddressIp,
                            Parameter.OperatorUser,
                            Parameter.UserLogin);
                    }
                    else
                    {
                        result = serviceHelper.DeleteServiceCardCba(Parameter.UserLogin, (int)Parameter.Company, (int)Parameter.UserType, (int)Parameter.ServiceType, Parameter.ServiceId, Parameter.AddressIp, Parameter.OperatorUser, null, Parameter.SkipNotifyMail);
                    }
                }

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
                            throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_PUTAUTOMATICRENEWAL_ALREADY_ENABLED)
                            {
                                SystemException = new Exception(result.ResultMessage)
                            };
                        default:
                            throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                            {
                                SystemException = new Exception(string.Format(result.ResultMessage + " ResultCode: {0}", result.ResultMessage))
                            };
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
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}
