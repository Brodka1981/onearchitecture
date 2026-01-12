using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFGeography
{
    public class CreateCityValidator : WorkflowOperationValidatorBase<DTO.NewCity>
    {
        public override void Validate(DTO.NewCity body)
        {
            if (string.IsNullOrEmpty(body.CodiceCatastale))
            {
                throw new WorkflowOperationException(MessageCodesGeography.VLD_GEOGRAPHY_CITY_CADASTRAL_CODE_REQUIRED);
            }
        }
    }
}
