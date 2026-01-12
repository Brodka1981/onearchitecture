using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFCloudCreditNotification : WorkflowBase<DTO.CloudCreditNotificationRequest, ReadModel.CloudCreditNotificationResponse, WFCloudCreditNotificationValidator>
    {
        public WFCloudCreditNotification(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override ObservableCollection<IOperationBase> GetSteps()
        {            
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendCreditNotification(Parameter));          
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { /* Nothing to do... */ }
    }
}
