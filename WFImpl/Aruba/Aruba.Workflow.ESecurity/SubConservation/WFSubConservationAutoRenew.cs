using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class WFSubConservationAutoRenew : WorkflowBase<SubConservationOrderToRenew, GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>, NullWorkflowOperationValidator<SubConservationOrderToRenew>>
    {
        private readonly ISubConservationBL _bl;

        public WFSubConservationAutoRenew(MessageBrokerRequest message) : base(message) 
        {
            _bl = new SubConservationBL(UserContext);
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPGetSubConservationAutoRenew(new GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>()));
            steps.Add(new OPRenewSubConservationOrder(new GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            dynamic currentStep = null;

            if (CurrentStepNumber == 1)
                currentStep = operation as OPGetSubConservationAutoRenew;

            if (CurrentStepNumber == 2)
            {
                currentStep = operation as OPRenewSubConservationOrder;
                var previousParameter = (previousOperation as OPGetSubConservationAutoRenew).Result;
                currentStep.Parameter.ServiceAutoRenewItems = previousParameter.ServiceAutoRenewItems;
            }

            currentStep.Parameter.ServiceAutoRenewConfig.NotifyUserRenewOrder = ConfigurationManager.AppSettings["SubConservation.RenewNotify"].ToBool();
            currentStep.Parameter.ServiceAutoRenewConfig.NomeTabCollegamento = "ArubaDelivery.SubConservationServices";
            currentStep.Parameter.ServiceAutoRenewConfig.ServiceType = ServiceType.ConservazioneSostitutiva;
            currentStep.Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig = ServiziAddebitiAutomaticiConfig.ConservazioneSostitutiva;
        }

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }
    }
}