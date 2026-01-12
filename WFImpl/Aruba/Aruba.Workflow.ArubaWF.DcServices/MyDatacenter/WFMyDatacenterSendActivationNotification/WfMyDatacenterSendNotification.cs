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
    public class WFMyDatacenterSendNotification : WorkflowBase<DTO.MyDatacenterSendNotificationParameters, bool, MyDatacenterSendNotificationValidator>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFMyDatacenterSendNotification(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;

            //activating the corrisponding step based on notification I have to send:
            if (Parameter.NotificationType == NTF.NotificationTypes.AttivazioneMultiordineMYDC.NotificationTypeCode)
            {
                steps.Add(new OPSendMyDatacenterMultiOrderActivation(operationPar));
            }

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
