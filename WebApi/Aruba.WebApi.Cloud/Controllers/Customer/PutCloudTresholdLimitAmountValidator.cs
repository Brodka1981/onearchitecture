using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using System.Configuration;

namespace Aruba.WebApi.Cloud.Controllers.Customer
{
    public class PutCloudTresholdLimitAmountValidator : ApiControllerValidatorBase<DTO.CloudTresholdLimitAmount>
    {
        public PutCloudTresholdLimitAmountValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.CloudTresholdLimitAmount body)
        {
            var threshold = int.Parse(ConfigurationManager.AppSettings["CloudAutoRechargeThresholdMinValue"]);
            if (body.AmountLimit < threshold)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_THRESHOLD_MIN_VALUE.AddPar(threshold));
            }
            

        }
    }

    
}