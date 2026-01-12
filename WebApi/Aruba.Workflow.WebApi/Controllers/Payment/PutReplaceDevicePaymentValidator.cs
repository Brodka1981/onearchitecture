using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

using DTO = Aruba.Business.DTO;

using Aruba.Workflow.WebApi.Common.Helpers;

namespace Aruba.Workflow.WebApi.Controllers.Payment
{
    public class PutReplaceDevicePaymentValidator : ApiControllerValidatorBase<DTO.ReplaceDevicePayment>
    {
        public PutReplaceDevicePaymentValidator(ApiControllerBase controller)
           : base(controller)
        {
        }

        public override void Validate(DTO.ReplaceDevicePayment body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_REPLACEDEVICEPAYMENT_DATA_REQUIRED);

            if (body.DestinationDeviceId < 1 || body.SourceDeviceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_REPLACEDEVICEPAYMENT_DEVICEID_REQUIRED);
            }
        }
       
    }
}