using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using System.Configuration;

namespace Aruba.Workflow.Sms
{
    public class WFProcessSmsRenewByCredit : WorkflowBase<SmsRenew, GetSmsServicesToRenew, NullWorkflowOperationValidator<SmsRenew>>
    {
        public WFProcessSmsRenewByCredit(MessageBrokerRequest message)
            : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OpGetSmsToRenewByCredit(this.Parameter));
            steps.Add(new OPRenewSmsOrder(new GetSmsServicesToRenew()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    {
                        var currentStep = operation as OPRenewSmsOrder;

                        var previousParameter = (previousOperation as OpGetSmsToRenewByCredit).Result;

                        currentStep.Parameter.SmsServicesToRenew = previousParameter.SmsServicesToRenew;
                        currentStep.Parameter.SmsServiceGetSmsAutoRenewByCreditList = previousParameter.SmsServiceGetSmsAutoRenewByCreditList;
                        currentStep.Parameter.smsExcludedSmsServicesToRenew = previousParameter.smsExcludedSmsServicesToRenew;
                        currentStep.Parameter.ServiceAutoRenewConfig = new ServiceAutoRenewConfig();
                        currentStep.Parameter.ServiceAutoRenewConfig.NotifyUserRenewOrder = ConfigurationManager.AppSettings["SmsRenewNotify"].ToBool();
                        currentStep.Parameter.ServiceAutoRenewConfig.NomeTabCollegamento = "SmsMobyt";
                        currentStep.Parameter.ServiceAutoRenewConfig.ServiceType = ServiceType.SMS;
                        currentStep.Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig = ServiziAddebitiAutomaticiConfig.Sms;
                        break;
                    }
            }
        }

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }
    }
}
