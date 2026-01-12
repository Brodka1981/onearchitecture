using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aruba.WebApi.DcService.Controllers.VDSOpenStack
{
    public class VDSOpenStackValidator : ApiControllerValidatorBase<int?>
    {
        public VDSOpenStackValidator(ApiControllerBase controller)
                : base(controller)
        { }

        public override void Validate(int? serverId)
        {
            this.Validate(serverId);
        }

        public void Validate(int? serverId, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (serverId == null || serverId < 1) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.VDSOPENSTACK_SERVERID_REQUIRED);
            }

            var readModel = new TECHNO_SERV_ReadModelInterface(Controller.UserContext);
            Business.ReadModel.VDSOpenStackServerDetails serverDetails;
            try {
                serverDetails = readModel.GetValidVDSOpenStackServerDetails(serverId.Value);
            } catch (Exception ex){
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.VDSOPENSTACK_INVALID_SERVER.AddPar(serverId), ex);
            }

            if (Controller.UserContext.UserName != serverDetails.ArubaUserName) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.VDSOPENSTACK_UNAUTHORIZED_USER.AddPar(serverId, Controller.UserContext.UserName));
            }

            if (startDate.HasValue && endDate.HasValue) {
                this.Validate(startDate.Value, endDate.Value);
            }
        }

        private void Validate(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.VDSOPENSTACK_INVALID_DATETIME);
            }
        }

    }
}