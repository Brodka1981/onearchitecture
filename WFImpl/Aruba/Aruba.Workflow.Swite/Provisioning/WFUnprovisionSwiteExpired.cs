using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Swite.Provisioning
{
    public class WFUnprovisionSwiteExpired : WorkflowBase<SwiteUnprovisionExpired, List<SwiteExpiredDomainsResult>, NullWorkflowOperationValidator<SwiteUnprovisionExpired>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public WFUnprovisionSwiteExpired(MessageBrokerRequest message) : base(message) { }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>()
            {
                new OPGetExpiredServices(new SwiteUnprovisionParameters())
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        } 

        public override void ExecuteNextWorkflowAsync()
        {
            var switeExpiredServices = GetStepOperation<OPGetExpiredServices>().Result;

            foreach (var expired in switeExpiredServices)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Swite",
                   "Aruba.Workflow.Swite.Provisioning.WFUnprovisionSwite", new SwiteUnprovision()
                           {
                                IdDominio = expired.IdDominio,
                                DataScadenza = expired.DataScadenza,
                                NomeDominio = expired.NomeDominio,
                                NomeDominioSwite = expired.NomeDominioSwite,
                                Status = expired.Status,
                                Login = expired.Login,
                                GUID  = expired.GUID
                           }
                   );
            }
        }
    }
}
