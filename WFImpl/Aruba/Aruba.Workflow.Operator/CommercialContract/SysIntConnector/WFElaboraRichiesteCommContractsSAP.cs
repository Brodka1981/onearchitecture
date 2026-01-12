using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFElaboraRichiesteCommContractsSAP : WorkflowBase<DTO.WFElaboraRichiesteCommContractsSAP_Request, ReadModel.WFElaboraRichiesteCommContractsSAP_Response, NullWorkflowOperationValidator<DTO.WFElaboraRichiesteCommContractsSAP_Request>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFElaboraRichiesteCommContractsSAP(MessageBrokerRequest message) : base(message) { }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPElaboraRichiesteCommContractsSAP(operationPar));


            return steps;
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
        public override void ExecuteNextWorkflowAsync()
        {
            try
            {

                SendCallBackToSAP();
                

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (System.Exception ex)
            {
                throw new System.InvalidOperationException(string.Format(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_SENDCALLBACKTOSAP.Message, Aruba.WebApi.Operator.Controllers.CommercialContract.ExceptionHelper.GetMessage(ex)), ex);
            }

        }
        private void SendCallBackToSAP()
        {

            var paramRequest = new DTO.WFInviaEsitoRichiesteCommContractsSAP_Request { MaxDataToProcess = null };

            MessageBrokerResponse workflow = ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFInviaEsitoRichiesteCommContractsSAP", paramRequest, false);
            if (!workflow.Success)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_SENDCALLBACKTOSAP,workflow.ResultSystemMessage);
            }
        }

    }
}
