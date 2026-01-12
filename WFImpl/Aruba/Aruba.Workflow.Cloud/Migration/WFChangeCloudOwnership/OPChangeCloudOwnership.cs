using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.ServiceReferences;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPChangeCloudOwnership : OperationBase<DTO.ChangeCloudOwnershipRequest, RM.ChangeCloudOwnershipResult, NullWorkflowOperationValidator<DTO.ChangeCloudOwnershipRequest>>
    {
        public OPChangeCloudOwnership(DTO.ChangeCloudOwnershipRequest parameter) : base(parameter) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { /*Nothing to do*/ }

        public override void Run()
        {
            var technoCloudModel = new TECHNO_CLOUD_ModelInterface(UserContext);
            var technoCustRM = new TECHNO_CUST_ReadModelInterface(UserContext);

            var changeOwnershipResult = technoCloudModel.ChangeCloudOwnership(Parameter.IDLogin, Parameter.NewIDLogin);
            if (changeOwnershipResult?.IDCloudComputing == null)
            {
                throw new System.Exception("Cannot find an Active Cloud Service for specified login");
            }

            var login = technoCustRM.GetLoginByLoginId(Parameter.NewIDLogin);
            using (var wsAdminClient = new ServiceManager().GetWsAdminService())
            {
                var updateUserResult = wsAdminClient.UpdateUser(new ServiceReferences.WsAdminService.UserData
                {
                    UserId = changeOwnershipResult.UserID.Value,
                    UserExternalId = login.Login
                });
                
                if (!updateUserResult.Success)
                {
                    throw new System.Exception(updateUserResult.ResultMessage);
                }
            }

            Result = new RM.ChangeCloudOwnershipResult
            {
                CompanyID = changeOwnershipResult.CompanyID.GetValueOrDefault(),
                UserID = changeOwnershipResult.UserID.GetValueOrDefault(),
                Username = changeOwnershipResult.UserName
            };
        }
    }
}
