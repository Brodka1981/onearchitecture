using System;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP02_TakeOver_FlexibleContractTakeOver : OperationBase<DTO.SetFlexibleContractRequest, RM.SetFlexibleContractResult, NullWorkflowOperationValidator<DTO.SetFlexibleContractRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OP02_TakeOver_FlexibleContractTakeOver(DTO.SetFlexibleContractRequest parameter)
            : base(parameter)
        { }

        public override void Run()
        {
            var serviceManager = new ServiceReferences.ServiceManager();
            using (var wsAdmin = serviceManager.GetWsAdminService())
            {
                var getUserResult = wsAdmin.GetUserByUserName(Parameter.businessPartner.@ref.commercialContract.aru);
                if (!getUserResult.Success)
                {
                    throw new Exception(getUserResult.ResultMessage);
                }

                //aggiornamento dei Contacts
                var changeUserResult = wsAdmin.ChangeUserData(getUserResult.Value.UserId, Parameter.techContacts.email, Parameter.businessPartner.@ref.commercialContract.login, Parameter.techContacts.phoneNo);
                if (!changeUserResult.Success)
                {
                    throw new Exception(changeUserResult.ResultMessage);
                }
            }
        }

        public override void Reverse()
        { }
    }
}
