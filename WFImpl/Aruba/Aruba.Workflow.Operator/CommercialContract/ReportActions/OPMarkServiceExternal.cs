using System;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPMarkServiceExternal : OperationBase<DTO.MarkServiceExternalRequest, bool, NullWorkflowOperationValidator<DTO.MarkServiceExternalRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPMarkServiceExternal(DTO.MarkServiceExternalRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var technorailModel = new TECHNO_COMM_ModelInterface(UserContext);
                technorailModel.UpdateCommercialContractResourceStatusByServiceId(Parameter.ServiceId, CommercialContractServiceStatus.OutsideContract);
                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_MARKEXTERNALSERVICE_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}