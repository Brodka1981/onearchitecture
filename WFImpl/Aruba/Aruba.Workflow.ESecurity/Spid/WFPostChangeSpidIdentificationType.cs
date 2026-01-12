using System.Collections.ObjectModel;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;


namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFPostChangeSpidIdentificationType : WorkflowBase<ChangeSPIDIdentificationTypeRequest, ChangeSPIDIdentificationTypeResponse, NullWorkflowOperationValidator<ChangeSPIDIdentificationTypeRequest>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public WFPostChangeSpidIdentificationType(MessageBrokerRequest message) : base(message)
        {
            _spidBl = new SPIDBL(new ProviderMapper(), new BusinessMapper(), UserContext, null);
            this.Steps.Add(new OPChangeSPIDIdentificationType(_spidBl, Parameter));
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }
    }
}
