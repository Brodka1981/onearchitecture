using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using Aruba.Workflow.ESecurity.SubConservation;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class WFGetQuota : WorkflowBase<Business.DTO.UsernameRequest, Business.DTO.QuotaResponse, NullWorkflowOperationValidator<Business.DTO.UsernameRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFGetQuota(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPGetMigrationStatus(Parameter),
                new OPGetQuota(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;

                case 2:
                    OPGetMigrationStatus opPrev = previousOperation as OPGetMigrationStatus;
                    OPGetQuota opActual = operation as OPGetQuota;
                    if (opPrev.Result == null)
                        break;

                    opActual.DocFlyVersion = opPrev.Result.GetDocFlyVersionFromMigrationStatus();
                    break;
            }
        }
    }
}
