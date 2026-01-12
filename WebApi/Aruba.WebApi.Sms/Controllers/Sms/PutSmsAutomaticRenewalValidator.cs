using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using RM = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Sms.Controllers.Sms
{
    public class PutSmsAutomaticRenewalValidator : ApiControllerValidatorBase<DTO.SmsAutomaticRenewal>
    {      
        public PutSmsAutomaticRenewalValidator(ApiControllerBase controller) : base(controller)
        {     
        }

        public override void Validate(DTO.SmsAutomaticRenewal smsAutomaticRenewal)
        {
            if (smsAutomaticRenewal == null || smsAutomaticRenewal.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesSms.VLD_PUT_SMS_AUTOMATIC_RENEWAL_REQUIRED);
            }

            if (smsAutomaticRenewal.Enable && (smsAutomaticRenewal.AutoRenewLimit == null || smsAutomaticRenewal.IDVarianteArticolo == null 
                || smsAutomaticRenewal.DeviceType == null || smsAutomaticRenewal.DeviceId == null))
            {
                throw new WorkflowOperationException(MessageCodesSms.VLD_PUT_SMS_AUTOMATIC_RENEWAL_ENABLE_PARAM_REQUIRED);
            }

            if (smsAutomaticRenewal.Enable && (smsAutomaticRenewal.AutoRenewLimit < 1 || smsAutomaticRenewal.IDVarianteArticolo < 1
                || smsAutomaticRenewal.DeviceId < 1))
            {
                throw new WorkflowOperationException(MessageCodesSms.VLD_PUT_SMS_AUTOMATIC_RENEWAL_ENABLE_PARAM_INVALID);
            }

            
        }

        
    }
}