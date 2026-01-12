using System.Configuration;
using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Esecurity;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Workflow.ESecurity.Spid.WFValidators;
using Aruba.Interfaces.Esecurity.Interfaces;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFSpidAutoRenew : WorkflowBase<SpidOrderToRenew, SpidOrderToRenewResult<Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico>, WFSpidAutoRenewValidator>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        private readonly ISpidProvisioningProvider _spidProvider;

        public WFSpidAutoRenew(MessageBrokerRequest message) : base(message)
        {
            var pkOtpMobile = ConfigurationManager.AppSettings["Spid.ProductOTPMobile"];
            var providerMapper = new ProviderMapper();
            var businessMapper = new BusinessMapper();
            var bl = new SPIDBL(providerMapper,
                           businessMapper,
                           UserContext,
                           new SpidBusinessConfiguration(
                               ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                               ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                               int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"])
                ));

            _spidProvider = new ExentricaSpidProvider(
                            providerMapper,
                            businessMapper,
                            ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"],
                            ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"],
                            ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]
                            );

            this.Steps.Add(new OPGetSpidAutoRenewOrders(
                bl,
                _spidProvider,
                new SpidAutoRenewSetUp()
                {
                    ClassOfServiceID = Business.DTO.Enums.ClassOfService.Spid
                },
                pkOtpMobile,
                int.Parse(ConfigurationManager.AppSettings["Spid.IDArticleOrder"])
            ));

            this.Steps.Add(new OPAutoRenewSpidOrder(
                bl,
                _spidProvider,
                pkOtpMobile,
                new SpidOrderToRenewResult<Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico>())
                );
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (CurrentStepNumber == 2)
            {
                dynamic currentStep = operation as OPAutoRenewSpidOrder;
                var previousPar = (previousOperation as OPGetSpidAutoRenewOrders).Result;
                currentStep.Parameter.ServiceAutoRenewItems = previousPar.ServiceAutoRenewItems;
            }
        }

        public override SpidOrderToRenewResult<Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico> GetResult()
        {
            var AutoRenewOperation = GetStepOperation<OPAutoRenewSpidOrder>();

            return new SpidOrderToRenewResult<Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico>()
            {
                RenewItemErrors = AutoRenewOperation.Result.RenewItemErrors,
                RenewItemMessages = AutoRenewOperation.Result.RenewItemMessages,
            };
        }

        public override void ExecuteNextWorkflowAsync()
        {
            _spidProvider.Dispose();
        }
    }
}
