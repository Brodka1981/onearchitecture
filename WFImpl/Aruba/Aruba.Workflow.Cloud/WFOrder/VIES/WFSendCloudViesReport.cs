using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFSendCloudViesReport : WorkflowBase<DTO.SendCloudViesReportInput, DTO.SendCloudViesReportOutput, NullWorkflowOperationValidator<DTO.SendCloudViesReportInput>>
    {
        public WFSendCloudViesReport(MessageBrokerRequest message) : base(message){ }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            //Get cloud orders "In Evasione" and check if VAT should be sent in report
            steps.Add(new OPGetCloudVatNotValid(Parameter));
            //Send report
            steps.Add(new OPSendEmailForCloudViesReport(Parameter)); //Full list will be set by SetOperationParameter

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
