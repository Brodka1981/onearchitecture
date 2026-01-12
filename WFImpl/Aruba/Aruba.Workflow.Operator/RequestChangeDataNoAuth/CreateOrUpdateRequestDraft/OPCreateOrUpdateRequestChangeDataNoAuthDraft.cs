using System;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;

namespace Aruba.Workflow.Operator
{
    public class OPCreateOrUpdateRequestChangeDataNoAuthDraft : OperationBase<DTO.RequestChangeDataNoAuthDraft, ReadModel.RequestChangeDataNoAuthDetail, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthDraft>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateOrUpdateRequestChangeDataNoAuthDraft(DTO.RequestChangeDataNoAuthDraft parameter) : base(parameter) { }

        public override void Run()
        {
            if (!Parameter.IPClient.Is_Valid_IP_Format())
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.VLD_IP_FORMAT_INVALID);
            }

            Guid? requestId;
            try
            {
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                requestId = procedureInterne_ModelInterface.RequestChangeDataNoAuth_CreateOrUpdateRequestDraft(Parameter);
            }
            catch (Exception ex)
            {
                string innerExceptionMessage = string.Format("[InnerException Message]: {0}, \n\n[InnerException Source]: {1}, \n\n[InnerException Stack]: {2}",
                        ex.InnerException != null ? ex.InnerException.Message : null,
                        ex.InnerException != null ? ex.InnerException.Source : null,
                        ex.InnerException != null ? ex.InnerException.StackTrace : null);
                var message = ex.InnerException != null ? string.Format("{0}\n\n{1}", ex.ToString(), innerExceptionMessage) : ex.ToString();
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_CREATE_OR_UPDATE_REQUEST, message);
            }

            try
            {
                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
                if (requestId.HasValue)
                {
                    Result = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_GetRequestDetail(requestId.Value);
                }
            }
            catch (Exception ex)
            {

                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_GET_REQUEST_DETAILS, ex.ToString());
            }
        }

        public override void Reverse()
        {
        }


    }

}