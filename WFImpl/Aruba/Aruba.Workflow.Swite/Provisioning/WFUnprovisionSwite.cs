using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Swite.Provisioning
{
    public class WFUnprovisionSwite : WorkflowBase<SwiteUnprovision, SwiteUnprovisionResult, NullWorkflowOperationValidator<SwiteUnprovision>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public WFUnprovisionSwite(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPMakeSwiteUnprovision(new SwiteUnprovision()));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    ((OPMakeSwiteUnprovision)operation).Parameter.Login = Parameter.Login;
                    ((OPMakeSwiteUnprovision)operation).Parameter.IdDominio = Parameter.IdDominio;
                    ((OPMakeSwiteUnprovision)operation).Parameter.NomeDominio = Parameter.NomeDominio;
                    ((OPMakeSwiteUnprovision)operation).Parameter.NomeDominioSwite = Parameter.NomeDominioSwite;
                    ((OPMakeSwiteUnprovision)operation).Parameter.Status = Parameter.Status;
                    ((OPMakeSwiteUnprovision)operation).Parameter.DataScadenza = Parameter.DataScadenza;
                    ((OPMakeSwiteUnprovision)operation).Parameter.GUID = Parameter.GUID;
                    break;
            }
        }
    }
}
