using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;


namespace Aruba.Workflow.ArubaWF.WFGeography
{
    public class UpdateCityValidator : WorkflowOperationValidatorBase<DTO.ModifiedCity>
    {
        public override void Validate(DTO.ModifiedCity body)
        {
            if (string.IsNullOrEmpty(body.CodiceCatastaleOld))
            {
                throw new WorkflowOperationException(MessageCodesGeography.VLD_GEOGRAPHY_CITY_CADASTRAL_CODE_REQUIRED);
            }
        }
    }
}
