using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class WFActivateContract : WorkflowBase<DTO.ContractToActivation, bool, NullWorkflowOperationValidator<DTO.ContractToActivation>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFActivateContract(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPActivateContract(Parameter));
            //steps.Add(new OPCreateServices(new List<int>()));
            //steps.Add(new OPMapContractElementsWithServices(new List<KeyValuePair<int,int>>()));        
    
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    //var currentStep2 = ((OPCreateServices)operation).Parameter;
                    //var previousStep2 = ((OPActivateContract)previousOperation).Result;

                    //foreach (var item in previousStep2)
                    //{
                    //    currentStep2.Add(item);
                    //}

                    break;
                case 3:
                    //var currentStep3 = ((OPMapContractElementsWithServices)operation).Parameter;
                    //var previousStep3 = ((OPCreateServices)previousOperation).Result;
                    
                    //foreach (var pair in previousStep3)
                    //{
                    //    currentStep3.Add(pair);
                    //}

                    break;
            }
        }
    }
}
