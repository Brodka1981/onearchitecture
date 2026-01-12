using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class ProcessPaymentFileValidator : WorkflowOperationValidatorBase<DTO.PaymentFileProcessRequest>
    {
        public override void Validate(DTO.PaymentFileProcessRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesImportPayment.VLD_PAYMENTFILE_DATA_REQUIRED);
        }
    }
}
