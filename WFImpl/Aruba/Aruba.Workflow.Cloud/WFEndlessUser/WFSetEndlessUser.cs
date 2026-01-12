using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFSetEndlessUser : WorkflowBase<DTO.SetEndlessUserRequest, object, NullWorkflowOperationValidator<DTO.SetEndlessUserRequest>>

    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public WFSetEndlessUser(MessageBrokerRequest message) 
            : base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
            {
                new OPSetEndlessUser(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
