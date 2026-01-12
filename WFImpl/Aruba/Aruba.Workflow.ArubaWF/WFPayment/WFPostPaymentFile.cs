using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using System.Collections.ObjectModel;



namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFPostPaymentFile : WorkflowBase<DTO.PaymentFile, int, PostPaymentFileValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFPostPaymentFile(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPostPaymentFile(Parameter));
            return steps;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            //chiamare wfprocesspaymentfile
            if (this.Result > 0)
            {

                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF",
                    "Aruba.Workflow.ArubaWF.WFPayment.WFProcessPaymentFile",
                    new DTO.PaymentFileProcessRequest
                    {
                        PaymentFileID = this.Result
                    });
            }
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }
    }
}
