using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class WFDeleteSubConservationExpiredServices : WorkflowBase<ProcessSubConservationServices, ManageSubConservationServicesResult, NullWorkflowOperationValidator<ProcessSubConservationServices>>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public WFDeleteSubConservationExpiredServices(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>() 
            {
                new OPDeleteSubConservationExpiredServices(Parameter),
                new OPNotifyServiceDeleted(Parameter),
                new OPCheckResults(Parameter),
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    {                        
                        //Aggiungere il risultato letto dallo step1 in un campo dello step2
                        var currentStep = operation as OPNotifyServiceDeleted;
                        currentStep.Parameter.OperationResults = GetStepOperation<OPDeleteSubConservationExpiredServices>().Result;
                        break;
                    }
                case 3:
                    {
                        //Aggiungere il risultato letto dallo step1 in un campo dello step2
                        var currentStep = operation as OPCheckResults;
                        currentStep.Parameter.OperationResults = GetStepOperation<OPDeleteSubConservationExpiredServices>().Result;
                        break;
                    }
            }
        }

        public override ManageSubConservationServicesResult GetResult()
        {
            return GetStepOperation<OPDeleteSubConservationExpiredServices>().Result;
        }
    }
}
