using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Spid.WFValidators;
using System.Collections.ObjectModel;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFSpidAutoRenewRemainder : WorkflowBase<SpidOrderToRenew, SpidOrderToRenewResult<ServizioAddebitoAutomatico>, WFSpidAutoRenewRemainderValidator>
    {
        private const int _remainderDaysLimit = 15;

        private readonly ISpidProvisioningProvider _spidProvider;

        public WFSpidAutoRenewRemainder(MessageBrokerRequest message) : base(message)
        {
            var providerMapper = new ProviderMapper();
            var businessMapper = new BusinessMapper();

            _spidProvider = new ExentricaSpidProvider(
                                        providerMapper,
                                        businessMapper,
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"],
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"],
                                        ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]);

            this.Steps.Add(new OPSpidAutoRenewRemainderGet(
                new SPIDBL(
                providerMapper,
                businessMapper,
                UserContext,
                new SpidBusinessConfiguration(
                    ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                    ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                    int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]))
                ),
                _spidProvider,
                _remainderDaysLimit));

            this.Steps.Add(new OPSpidAutoRenewRemainderSend(new SpidOrderToRenewResult<ServizioAddebitoAutomatico>()));
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (CurrentStepNumber == 2)
            {
                dynamic currentStep = operation as OPSpidAutoRenewRemainderSend;
                var previousPar = (previousOperation as OPSpidAutoRenewRemainderGet).Result;
                currentStep.Parameter.ServiceAutoRenewItems = previousPar.ServiceAutoRenewItems;
            }
        }

        public override SpidOrderToRenewResult<ServizioAddebitoAutomatico> GetResult()
        {
            var AutoRenewOperation = GetStepOperation<OPSpidAutoRenewRemainderGet>();

            return new SpidOrderToRenewResult<ServizioAddebitoAutomatico>()
            {
                RenewItemErrors = AutoRenewOperation.Result.RenewItemErrors,
                RenewItemMessages = AutoRenewOperation.Result.RenewItemMessages
            };
        }


        public override void ExecuteNextWorkflowAsync()
        {
            if(_spidProvider != null)
                _spidProvider.Dispose();
        }
    }
}
