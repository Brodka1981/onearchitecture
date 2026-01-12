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
    public class WFAbuseSuspendUser : WorkflowBase<DTO.SetUserSuspendedAbuseRequest, bool, NullWorkflowOperationValidator<DTO.SetUserSuspendedAbuseRequest>>
    {
        public WFAbuseSuspendUser(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var ops = new ObservableCollection<IOperationBase>();
            ops.Add(new OPAbuseSuspendCloudUser(this.Parameter));
            //ops.Add(new OPAbuseCloudPostSupportRequest(new DTO.AbuseCloud()));

            //il lock viene fatto sia in caso di sospensione soft che hard.
            ops.Add(new OPSetAbuseBlockVM(new DTO.SetAbuseBlockVMRequest()));
            return ops;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { 

            if(operation is OPAbuseCloudPostSupportRequest)
            {
                var prevStep = previousOperation as OPAbuseSuspendCloudUser;
                var currStep = operation as OPAbuseCloudPostSupportRequest;
                var openAskMeSupportRequest = previousOperation.GetResult<bool>();
                if (openAskMeSupportRequest)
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

            if (operation is OPSetAbuseBlockVM)
            {
                var prevStep = previousOperation as OPAbuseSuspendCloudUser;
                var currStep = operation as OPSetAbuseBlockVM;
                var openAskMeSupportRequest = previousOperation.GetResult<bool>();
                if (openAskMeSupportRequest)
                {
                    //prevStep.Parameter.IDSegnalazione = this.Parameter.IDSegnalazione;
                    currStep.Parameter.IDSegnalazione = this.Parameter.IDSegnalazione;
                }
                else
                {
                    //prevStep.Parameter.IDSegnalazione = -1;
                    currStep.Parameter.IDSegnalazione = -1;
                }
                currStep.Parameter.UpdateAbuseStatus = false;
            }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            var parameter = new DTO.AbuseCloud() { IDSegnalazione = this.Parameter.IDSegnalazione };
            base.ExecuteWorkflowAsync("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFAbuseCloudPostSupportRequestAsync", parameter);
        }
    }
}
