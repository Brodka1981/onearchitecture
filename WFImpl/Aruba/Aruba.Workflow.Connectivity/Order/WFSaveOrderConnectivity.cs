using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSaveOrderConnectivity : WorkflowBase<DTO.ConnectivityOrder, ReadModel.ConnectivityOrderResult, NullWorkflowOperationValidator<DTO.ConnectivityOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFSaveOrderConnectivity(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPSaveOrderConnectivityFiber(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            SendNotifications();

            SetLegalContractSignatures();
        }

        private void SendNotifications()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFSendMailForOrderConnectivity", new DTO.SendMailForConnectivityOrderInfo
            {
                OrderId = Result.OrderId,
                OrderDate = Result.OrderDate,
                ServiceId = Result.ServiceId
            });

            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberContactDataChangeToCustomer", new DTO.FiberContactDataChangeCustomerNotification
            {
                ServiceId = Result.ServiceId
            });
        }

        private void SetLegalContractSignatures()
        {
            if (Parameter.OrderSource == DTO.Enums.FiberServiceOrderSource.ArubaCart && Parameter.ContractSignatures != null && Parameter.ContractSignatures.Count > 0)
            {
                DTO.CustomerLegalContractSignature customerLegalContractSignature = new DTO.CustomerLegalContractSignature
                {
                    CompanyCode = UserContext.CompanyCode,
                    IdAnagrafica = UserContext.IDAnagraficaTechnorail.Value,
                    IdLogin = UserContext.IDLoginTechnorail.Value,
                    ContractSignatures = Parameter.ContractSignatures
                };
                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFLegalContract.WFSetLegalContract", customerLegalContractSignature);
            }
        }
    }
}