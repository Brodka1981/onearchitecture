using System.Linq;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.ESecurity.Controllers.Spid
{
    public class DeleteSpidServiceValidator : ApiControllerValidatorBase<DeleteSpidServiceRequest>
    {
        public DeleteSpidServiceValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DeleteSpidServiceRequest body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_REQUEST_NULL); 
            }

            if (body.ListOfServiceID == null || !body.ListOfServiceID.Any())
            { 
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICES_EMPTY); 
            }

        }
    }
}