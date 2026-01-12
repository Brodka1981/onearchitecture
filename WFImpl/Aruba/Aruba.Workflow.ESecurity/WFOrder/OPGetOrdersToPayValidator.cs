using System;
using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPGetOrdersToPayValidator : WorkflowOperationValidatorBase<GetOrdersToPayParameters>
    {
        public override void Validate(GetOrdersToPayParameters body)
        {
            if (body == null)
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                    {
                        $"GetOrdersToPayParameters",
                        $"is null"
                    }.ToArray())
                );

            if (Math.Abs(body.TechnorailArticle).Equals(0))
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                    {
                        $"TechnorailArticle",
                        $"invalid value"
                    }.ToArray())
                );


            if (!body.FromDate.HasValue)
                throw new WorkflowOperationException(
                      MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                      {
                          $"FromDate",
                          $"is null"
                      }.ToArray())
                 );

        }
    }
}
