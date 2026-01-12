using Aruba.Business.DTO.ESecurity;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;

namespace Aruba.Workflow.ESecurity
{
    public class WFPaymentReminder : WorkflowBase<PaymentReminderSetUp, List<PaymentReminderMailResult>, NullWorkflowOperationValidator<PaymentReminderSetUp>>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;

        public WFPaymentReminder(MessageBrokerRequest message) : base(message)
        {
            this._spidBusinessLayer = new SPIDBL(
                     new ProviderMapper(),
                    new BusinessMapper(),
                    UserContext,
                    new SpidBusinessConfiguration(
                            ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"],
                            ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"],
                            int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]))
                            );

            this.Steps.Add(new OPRetrieveOrderToPay(Parameter, _spidBusinessLayer));
            this.Steps.Add(new OPSendReminder(Parameter, _spidBusinessLayer));
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    var retrieveOperation = GetStepOperation<OPRetrieveOrderToPay>();
                    var retrieveOperationResult = retrieveOperation.Result;

                    var currentStep = (OPSendReminder)operation;
                    currentStep.Parameter.PaymentReminders = retrieveOperationResult;
                    break;
            }
        }

        public override List<PaymentReminderMailResult> GetResult()
        {
            var sendOperation = GetStepOperation<OPSendReminder>();
            return sendOperation.Result;
        }
    }
}
