using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;


namespace Aruba.Workflow.WebApi.Controllers.Payment
{
    public class GetPSD2AlertsValidator : ApiControllerValidatorBase<DTO.GetPSD2AlertsRequest>
    {
        
        public GetPSD2AlertsValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.GetPSD2AlertsRequest body)
        {
            
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_GETPSD2ALERTS_DATA_REQUIRED);

            if (string.IsNullOrEmpty(body.AlertTypes))
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_GETPSD2ALERTS_ALERTTYPE_REQUIRED);
            }

            try
            {                
                body.AlertTypes
                  .Split(',')
                  .ToList()
                  .ForEach(s =>
                  {
                      var outType = Enum.Parse(typeof(DTO.Enums.PSD2AlertType), s);
                      if (!Enum.IsDefined(typeof(DTO.Enums.PSD2AlertType), outType))
                          throw new InvalidCastException($"Unsupported type: {s}");
                  });
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_GETPSD2ALERTS_ALERTTYPE_REQUIRED.AddPar(body.AlertTypes), ex);
                
            }

            
        }
    }
}