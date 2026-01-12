using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFMyDatacenterSendServiceOfflineNotification : WorkflowBase<DTO.MyDatacenterSendServiceOfflineNotificationParameters, bool, MyDatacenterSendServiceOfflineNotificationValidator>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFMyDatacenterSendServiceOfflineNotification(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;

            steps.Add(new OPMyDatacenterSendServiceOfflineNotification(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
