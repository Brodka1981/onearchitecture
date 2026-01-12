using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOffer
{
    public class WFImportOffers : WorkflowBase<DTO.ImportOffersInput, ReadModel.ImportOffersOutput, NullWorkflowOperationValidator<DTO.ImportOffersInput>>
    {
        public WFImportOffers(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPImportOffers(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}