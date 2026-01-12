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
using Aruba.Workflow.WebApi.Entities;
using Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.Customer
{
    public class CloudIsActiveValidator : ApiControllerValidatorBase
    {
        public CloudIsActiveValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(ApiRequest apiRequest)
        {
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.Controller.UserContext);
            CustomerCloudDetails result = technoCloudReadModelInterface.GetCloudDetailsEntity(this.Controller.UserContext.UserName, this.Controller.UserContext.IDAnagraficaTechnorail.Value);

            if (result == null) {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
            }

            if (result.IsCloudDisabled)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_SERVICE_NOTACTIVE);
            }
        }
    }


}