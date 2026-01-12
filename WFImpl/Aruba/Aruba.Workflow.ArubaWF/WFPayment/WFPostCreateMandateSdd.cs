using System.Linq;
using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;
using System.Configuration;
using Aruba.Business.DTO;
using System.Collections.Generic;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFPostCreateMandateSdd : WorkflowBase<CreateMandateSddRequest, CreateMandateSddResponse, WFPostCreateMandateSddValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        

        public WFPostCreateMandateSdd(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            Parameter.SkipNotification = ConfigurationManager.AppSettings["CreateMandateSddSkipNotificationDefault"].ToBool();
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPostCreateMandateSdd(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation){}
    }
}


