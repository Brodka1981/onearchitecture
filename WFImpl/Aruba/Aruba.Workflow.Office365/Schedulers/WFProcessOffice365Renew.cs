using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using System.Configuration;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFProcessOffice365Renew : WorkflowBase<OrderToRenew, GetOrdersToRenewResult, NullWorkflowOperationValidator<OrderToRenew>>
    {
        public WFProcessOffice365Renew(MessageBrokerRequest message)
            : base(message)
        { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPGetOffice365ToRenew(this.Parameter));
            steps.Add(new OPRenewOffice365Order(new GetOrdersToRenewResult()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                {
                    var currentStep = operation as OPRenewOffice365Order;

                    var previousParameter = (previousOperation as OPGetOffice365ToRenew).Result;

                    currentStep.Parameter.ServiceAutoRenewItems = previousParameter.ServiceAutoRenewItems;
                    currentStep.Parameter.ServiceAutoRenewConfig.NotifyUserRenewOrder = ConfigurationManager.AppSettings["Office365RenewNotify"].ToBool();
                    currentStep.Parameter.ServiceAutoRenewConfig.NomeTabCollegamento = "ArubaDelivery.Office365Services";
                    currentStep.Parameter.ServiceAutoRenewConfig.ServiceType = ServiceType.Office365;
                    currentStep.Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig = ServiziAddebitiAutomaticiConfig.Office365;
                    break;
                }
            }
        }

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }
    }
}