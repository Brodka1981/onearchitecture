using Aruba.Business.DTO;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.WFValidators;
using System.Collections.ObjectModel;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFProcessSpidOrders : WorkflowBase<ProcessSpidOrders,
                                                    ESecurityOrderProcessingResponse,
                                                    WFProcessSpidOrdersValidator>
    {
        private readonly ISpidProvisioningProvider _spidProvider;

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void ExecuteNextWorkflowAsync()
        {
            _spidProvider?.Dispose();
        }

        public WFProcessSpidOrders(MessageBrokerRequest message) : base(message)
        {
            int spidRenewDaysLimit = int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]);
            var _providerMapper = new ProviderMapper();
            var _businessMapper = new BusinessMapper();

            _spidProvider = new ExentricaSpidProvider(
                _providerMapper,
                _businessMapper,
                ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"],
                ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"],
                ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]);

            this.Steps.Add(new OPProcessSpidOrders(
                new SPIDBL(
                    _providerMapper,
                    _businessMapper,
                    UserContext,
                    new SpidBusinessConfiguration(
                            ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                            ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                            spidRenewDaysLimit)
                ),
               _spidProvider,
                Parameter)
            );
        }



    }
}
