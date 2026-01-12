using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFAbuseBlockVM : WorkflowBase<DTO.SetAbuseBlockVMRequest, DTO.SetAbuseBlockVMRequestResult, NullWorkflowOperationValidator<DTO.SetAbuseBlockVMRequest>>
    {
        public WFAbuseBlockVM(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var ops = new ObservableCollection<IOperationBase>();
            ops.Add(new OPSetAbuseBlockVM(this.Parameter));
            //ops.Add(new OPAbuseCloudPostSupportRequest(new DTO.AbuseCloud()));
            return ops;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPAbuseCloudPostSupportRequest)
            {
                var prevStep = previousOperation as OPSetAbuseBlockVM;
                var currStep = operation as OPAbuseCloudPostSupportRequest;
                var openAskMeSupportRequest = previousOperation.GetResult<DTO.SetAbuseBlockVMRequestResult>();
                if (openAskMeSupportRequest.Result)
                {
                    //prevStep.Parameter.IDSegnalazione = this.Parameter.IDSegnalazione;
                    currStep.Parameter.IDSegnalazione = this.Parameter.IDSegnalazione;
                }
                else
                {
                    //prevStep.Parameter.IDSegnalazione = -1;
                    currStep.Parameter.IDSegnalazione = -1;
                }
            }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            var parameter = new DTO.AbuseCloud() { IDSegnalazione = this.Parameter.IDSegnalazione };
            base.ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFAbuseCloudPostSupportRequestAsync", parameter);
        }
    }
}
