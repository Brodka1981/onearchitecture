using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractDeleteSubentriPosizioniSAP : OperationBase<DTO.CommercialContractDeleteSubentriPosizioniSAP, bool, NullWorkflowOperationValidator<DTO.CommercialContractDeleteSubentriPosizioniSAP>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPCommercialContractDeleteSubentriPosizioniSAP(DTO.CommercialContractDeleteSubentriPosizioniSAP parameter) : base(parameter) { }

        public override void Reverse()
        {
        }

        public override void Run()
        {
            try
            {
                var technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                technorailModelInterface.DeleteCommContractsSAPSubentriPosizioniSAP(Parameter.IDContratto, Parameter.IDVersione, Parameter.IsChild, Parameter.CorrelationID);

                Result = true;
            }
            catch (Exception e)
            {
                Result = false;

                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_DELETE_SUBENTRIPOSIZIONISAP_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }
    }
}