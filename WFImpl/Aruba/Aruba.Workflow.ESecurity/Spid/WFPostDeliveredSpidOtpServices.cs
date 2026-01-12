using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFPostDeliveredSpidOtpServices : WorkflowBase<DTO.PostDeliveredSpidOtpServicesRequest, ReadModel.PostDeliveredSpidOtpServicesResponse, NullWorkflowOperationValidator<DTO.PostDeliveredSpidOtpServicesRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFPostDeliveredSpidOtpServices(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
            {
                new OPPostDeliveredSpidOtpServices(Parameter),
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
