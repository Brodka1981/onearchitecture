using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class WFDocFlyLogin : WorkflowBase<DTO.SecureDocFlyLoginRequest, DTO.DocFlyLoginResponse, NullWorkflowOperationValidator<DTO.SecureDocFlyLoginRequest>>
    {
        public override bool CanRetry
        {
            get
            {
                return false;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public WFDocFlyLogin(MessageBrokerRequest message): base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDocFlyLogin(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }



        public override DTO.DocFlyLoginResponse GetResult()
        {
            var docFlyLoginOp = GetStepOperation<OPDocFlyLogin>();

            return docFlyLoginOp.Result;            
        }
    }
}
