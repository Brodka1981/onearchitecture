using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ESecurity.DocFly;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using Aruba.Workflow.ESecurity.SubConservation;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFGetInfoAzienda : WorkflowBase<DTO.GetInfoAziendaRequest, DTO.GetInfoAziendaResponse, NullWorkflowOperationValidator<DTO.GetInfoAziendaRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFGetInfoAzienda(MessageBrokerRequest message) : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPGetMigrationStatus(new DTO.UsernameRequest() { Username = Parameter.username }));
            steps.Add(new OPGetInfoAzienda(operationPar));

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
                    OPGetInfoAzienda opActual = operation as OPGetInfoAzienda;
                    if (opPrev.Result == null)
                        break;

                    opActual.DocFlyVersion = opPrev.Result.GetDocFlyVersionFromMigrationStatus();
                    break;
            }

        }
    }
}
