using Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class GetSpidOrdersParameterValidator : WorkflowOperationValidatorBase<GetSpidOrdersParameter>
    {
        public override void Validate(GetSpidOrdersParameter body)
        {
            if (body == null)
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_INVALID_PARAMETERS
                        .AddPar(
                            new List<string>()
                            {
                                "GetSpidOrdersParameter",
                                "is null"
                            }
                        )
                );

            if (body.PaymentDeadlineDays <= 0)
            {
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_INVALID_PARAMETERS
                    .AddPar(
                        new List<string>()
                        {
                            "PaymentDeadlineDays",
                            "Invalid value : " + body.PaymentDeadlineDays.ToString()
                        }
                    )
                );
            }
        }
    }
}
