using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class WFSuspendSubConservationExpiredServices : WorkflowBase<DTO.ProcessSubConservationServices, ReadModel.ManageSubConservationServicesResult, NullWorkflowOperationValidator<DTO.ProcessSubConservationServices>>
    {
        public WFSuspendSubConservationExpiredServices(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry
        { get { return false; } }

        public override bool CanReverse
        { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            //TODO: Add steps
            steps.Add(new OPSuspendSubConservationExpiredServices(Parameter));
            steps.Add(new OPNotifySuspension(Parameter));
            steps.Add(new OPCheckResults(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            bool passParam = false;

            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    {
                        passParam = true;
                        var retrieveOperation = GetStepOperation<OPSuspendSubConservationExpiredServices>();
                        var retrieveOperationResult = retrieveOperation.Result;
                        var currentStep = (OPNotifySuspension)operation;
                        //Aggiungere il risultato letto dallo step1 in un campo dello step2
                        currentStep.Parameter.OperationResults = retrieveOperationResult;

                        break;
                    }
                case 3:
                    {
                        passParam = false;
                        var retrieveOperation = GetStepOperation<OPSuspendSubConservationExpiredServices>();
                        var retrieveOperationResult = retrieveOperation.Result;
                        var currentStep = (OPCheckResults)operation;
                        //Aggiungere il risultato letto dallo step1 in un campo dello step3
                        currentStep.Parameter.OperationResults = retrieveOperationResult;
                        break;
                    }
            }

            if (passParam)
            {
               

            }
        }


        public override ReadModel.ManageSubConservationServicesResult GetResult()
        {
            var retrieveOperation = GetStepOperation<OPSuspendSubConservationExpiredServices>();
            return retrieveOperation.Result; ;
        }        
    }
}
