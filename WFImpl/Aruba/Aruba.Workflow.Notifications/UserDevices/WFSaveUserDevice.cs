using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.UserDevices
{
    public sealed class WFSaveUserDevice : WorkflowBase<DTO.SaveUserDevice,
        RM.WFSaveUserDeviceResult, NullWorkflowOperationValidator<DTO.SaveUserDevice>>
    {
        public WFSaveUserDevice(MessageBrokerRequest message) 
            : base(message)
        { }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSaveUserDevice(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
