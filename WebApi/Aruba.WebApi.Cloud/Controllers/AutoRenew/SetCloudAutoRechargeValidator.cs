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

namespace Aruba.WebApi.Cloud.Controllers.Order
{
    public class SetCloudAutoRechargeValidator : ApiControllerValidatorBase<DTO.SetCloudAutoRechargeParameter>
    {
        public SetCloudAutoRechargeValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.SetCloudAutoRechargeParameter body)
        {
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.Controller.UserContext);
            var cloudComputing = technoCloudReadModelInterface.GetCloudComputingByServiceID(body.CloudComputingId);
            //if(cloudComputing.IDLogin != this.Controller.UserContext.IDLoginTechnorail)
            //{
            //    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_USERLOGGED_CANT_SET_AUTORECHARGE.AddPar(this.Controller.UserContext.IDLoginTechnorail, body.CloudComputingId));                
            //}

            if(body.EnableAutoRecharge.HasValue && body.EnableAutoRecharge.Value == true && !body.DeviceId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CANT_SET_AUTORECHARGE_DEVICEID_NOT_VALUED.AddPar(body.CloudComputingId));
            }

            if (body.EnableAutoRecharge.HasValue && body.EnableAutoRecharge.Value == true && !body.CreditThreshold.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CANT_SET_AUTORECHARGE_THRESHOLD_NOT_VALUED.AddPar(body.CloudComputingId));
            }

            if (body.EnableAutoRecharge.HasValue && body.EnableAutoRecharge.Value == true && !body.CreditToRecharge.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CANT_SET_AUTORECHARGE_CREDITTORECHARGE_NOT_VALUED.AddPar(body.CloudComputingId));
            }

            var threshold = int.Parse(ConfigurationManager.AppSettings["CloudAutoRechargeThresholdMinValue"]);
            if (body.EnableAutoRecharge.HasValue && body.EnableAutoRecharge.Value == true && body.CreditThreshold.Value < threshold)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_THRESHOLD_MIN_VALUE.AddPar(threshold));
            }

            var toRecharge = int.Parse(ConfigurationManager.AppSettings["CloudAutoRechargeToRechargeMinValue"]);
            if (body.EnableAutoRecharge.HasValue && body.EnableAutoRecharge.Value == true && body.CreditToRecharge.Value < toRecharge)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CREDITTORECHARGE_MIN_VALUE.AddPar(toRecharge));
            }
        }
    }

    
}