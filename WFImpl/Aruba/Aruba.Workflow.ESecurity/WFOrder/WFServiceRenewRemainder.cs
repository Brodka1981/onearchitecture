using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFServiceRenewRemainder : WorkflowBase<RenewRemainderSetup, 
                                                        List<RenewRemainderResult>, 
                                                        NullWorkflowOperationValidator<RenewRemainderSetup>>
    {
        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return true; } }

        public WFServiceRenewRemainder(MessageBrokerRequest message) : base(message)
        {
            var bl = new Interfaces.Esecurity.SubConservationBL(userContext: UserContext);

            Steps.Add(new OPRetrieveExpiringServices(bl, Parameter));
            Steps.Add(new OpSendRenewRemainder(bl, Parameter));
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OpSendRenewRemainder)
            {
                var retrieveService = GetStepOperation<OPRetrieveExpiringServices>();
                if (   retrieveService != null 
                    && retrieveService.Result != null
                    && retrieveService.Result.Any(a => a.Success)
                    )
                {
                    var currentStep = operation as OpSendRenewRemainder;
                    currentStep.Parameter.RenewRemainders = new List<RenewRemainderResult>(retrieveService.Result.Where(b => b.Success));
                }
            }
        }


    }
}
