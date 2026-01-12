using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFSyncPleskComunicazioniLicenze : WorkflowBase<DTO.WFSyncPleskComunicazioniLicenze_Request, ReadModel.WFSyncPleskComunicazioniLicenze_Response, NullWorkflowOperationValidator<DTO.WFSyncPleskComunicazioniLicenze_Request>>
     {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSyncPleskComunicazioniLicenze(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSyncPleskComunicazioniLicenze(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
