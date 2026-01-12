using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFPleskLicensesELS: WorkflowBase<DTO.WFPleskLicensesELS_Request, CommercialContractNullWorkflowResult, NullWorkflowOperationValidator<DTO.WFPleskLicensesELS_Request>>
    {
    
            public override bool CanReverse { get { return true; } }
            public override bool CanRetry { get { return true; } }

            public WFPleskLicensesELS(MessageBrokerRequest message) : base(message) { }
            public override ObservableCollection<IOperationBase> GetSteps()
            {
                var steps = new ObservableCollection<IOperationBase>();

                var operationPar = Parameter;
                steps.Add(new OPPleskLicensesELS(operationPar));


                return steps;
            }
            public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
            {
            }


        
    }

}
