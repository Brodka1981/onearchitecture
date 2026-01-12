using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProgramStopAndGo : WorkflowBase<DTO.FiberServiceStopGoRequest, ReadModel.ProgramFiberServiceStopGoResult, NullWorkflowOperationValidator<DTO.FiberServiceStopGoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProgramStopAndGo(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPProgramStopAndGo(Parameter),
                new OPNotifyFiberStopGoEventToCustomer(new DTO.FiberServiceStopGoParameters()
                {
                    ServiceId = Parameter.ServiceId,
                    StartDate = Parameter.StartDate,
                    EndDate = Parameter.StopDate,
                    SendEmail = true,
                    EventType = DTO.Enums.FiberServiceEventType.StopGoActivation,
                    EventId = Guid.NewGuid().ToString()
                })
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
