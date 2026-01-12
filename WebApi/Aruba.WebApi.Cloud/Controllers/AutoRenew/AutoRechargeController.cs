using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Cloud.Controllers.Order;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.CloudComputing
{
    public class AutoRechargeController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.SetCloudAutoRechargeResult> SetCloudAutoRecharge([FromBody]DTO.SetCloudAutoRechargeParameter par)
        {
            var validator = new SetCloudAutoRechargeValidator(this);
            validator.Validate(par);

            return ExecuteWorkflow<DTO.SetCloudAutoRechargeParameter, ReadModel.SetCloudAutoRechargeResult>(par);
        }

        [HttpPost]
        public ApiResponse<ReadModel.MakeCloudAutoRechargeResult> MakeCloudAutoRecharge([FromBody]DTO.MakeCloudAutoRechargeParameter par)
        {
            var validator = new MakeCloudAutoRechargeValidator(this);
            validator.Validate(par);

            return ExecuteWorkflow<DTO.MakeCloudAutoRechargeParameter, ReadModel.MakeCloudAutoRechargeResult>(par);
        }
    }
}