using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP03_InsertUpdate_ActivateCloudUser : InsertUpdate_StepBase
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        protected override int ErrorCode { get { return 502; } }

        public OP03_InsertUpdate_ActivateCloudUser(DTO.SetFlexibleContract_InsertUpdateContext parameter)
            : base(parameter)
        { }

        protected override void RunStep()
        {
            var technoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var technoCommMI = new TECHNO_CLOUD_ModelInterface(UserContext);

            var cc = technoCloudRMI.GetCloudComputingByServiceID(Context.CloudComputingId.Value);
            if (cc.ServiceState == RM.Enums.CloudServiceState.ActivationKO || cc.ServiceState == RM.Enums.CloudServiceState.InActivation)
            {
                technoCommMI.SetCloudServiceStatus(
                    Context.CloudComputingId.Value,
                    (int)RM.Enums.CloudServiceState.Active,
                    Context.CloudUser.UserId,
                    Context.CloudUser.CompanyId,
                    Context.CloudUser.Username);
            }
        }

        public override void Reverse()
        { }
    }
}
