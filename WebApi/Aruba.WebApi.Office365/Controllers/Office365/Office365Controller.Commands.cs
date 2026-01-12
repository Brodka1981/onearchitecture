using Aruba.Business.DTO;
using Aruba.Business.DTO.Office365;
using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.WebApi.Office365.Controllers.Office365
{
    public partial class Office365Controller : ApiControllerBase
    {
        public ApiResponse<CreateOffice365Result> PostOffice365Service(CreateOffice365Service createOffice365Service)
        {
            return ExecuteWorkflow<CreateOffice365Service, CreateOffice365Result>(createOffice365Service);
        }

        public ApiResponse<CreateOffice365NoteResult> PostOffice365ServiceNote(CreateOffice365Note createOffice365Result)
        {
            return ExecuteWorkflow<CreateOffice365Note, CreateOffice365NoteResult>(createOffice365Result);
        }

        public ApiResponse<SuspendOffice365ServiceResult> PutSuspendOffice365Service(Office365Service service)
        {
            return ExecuteWorkflow<Office365Service, SuspendOffice365ServiceResult>(service);
        }

        public ApiResponse<ActivateOffice365ServiceResult> PutActivateOffice365Service(Office365Service service)
        {
            return ExecuteWorkflow<Office365Service, ActivateOffice365ServiceResult>(service);
        }

        public ApiResponse<ChangeOffice365MicrosoftDataResult> PutChangeOffice365MicrosoftData(ChangeOffice365MicrosoftData changeOffice365MicrosoftData)
        {
            return ExecuteWorkflow<ChangeOffice365MicrosoftData, ChangeOffice365MicrosoftDataResult>(changeOffice365MicrosoftData);
        }

        public ApiResponse<ChangeOffice365StatusResult> PutChangeOffice365ServiceStatus(ChangeOffice365Status changeOffice365Status)
        {
            return ExecuteWorkflow<ChangeOffice365Status, ChangeOffice365StatusResult>(changeOffice365Status);
        }

        public ApiResponse<ChangeOffice365EmailAddressResult> PutChangeOffice365ServiceEmailAddress(ChangeOffice365EmailAddress changeOffice365EmailAddress)
        {
            return ExecuteWorkflow<ChangeOffice365EmailAddress, ChangeOffice365EmailAddressResult>(changeOffice365EmailAddress);
        }

        public ApiResponse<SyncOffice365MicrosoftDataResult> PutSyncOffice365MicrosoftData(SyncOffice365MicrosoftData syncOffice365MicrosoftData)
        {
            return ExecuteWorkflow<SyncOffice365MicrosoftData, SyncOffice365MicrosoftDataResult>(syncOffice365MicrosoftData);
        }

        public ApiResponse<ChangeOffice365PasswordResult> PutOffice365PasswordChange(ChangeOffice365Password changeOffice365Password)
        {
            var result = ExecuteWorkflowEx<ChangeOffice365Password, ChangeOffice365PasswordResult>(
                value: changeOffice365Password,
                workflowClassAssembly: "Aruba.Workflow.Office365",
                workflowClassName: "Aruba.Workflow.Office365.Management.WFChangeOffice365Password",
                isAsync: true,
                validator: new PutOffice365PasswordChangeValidator(this),
                referenceId: (changeOffice365Password != null) ? changeOffice365Password.ServiceID : new System.Nullable<int>(),
                referenceValue: (changeOffice365Password != null) ? "SERVICEID" : null);
            return result;
        }        

        public ApiResponse<Office365MicrosoftRefreshTokenUrlResult> PutOffice365MicrosoftRefreshTokenUrl(Office365MicrosoftRefreshTokenUrl microsoftRefreshTokenUrlResult)
        {
            var result = ExecuteWorkflowEx<Office365MicrosoftRefreshTokenUrl, Office365MicrosoftRefreshTokenUrlResult>(
               value: microsoftRefreshTokenUrlResult,
               workflowClassAssembly: "Aruba.Workflow.Office365",
               workflowClassName: "Aruba.Workflow.Office365.Management.WFGetMicrosoftRefreshTokenUrl",
               isAsync: false,
               referenceId: null,
               referenceValue: null
            );
            return result;
        }

        public ApiResponse<Office365CreateMicrosoftRefreshTokenResult> PutOffice365CreateMicrosoftRefreshToken(Office365CreateMicrosoftRefreshToken microsoftRefreshToken)
        {
            var result = ExecuteWorkflowEx<Office365CreateMicrosoftRefreshToken, Office365CreateMicrosoftRefreshTokenResult>(
               value: microsoftRefreshToken,
               workflowClassAssembly: "Aruba.Workflow.Office365",
               workflowClassName: "Aruba.Workflow.Office365.Management.WFCreateMicrosoftRefreshToken",
               isAsync: false,
               referenceId: null,
               referenceValue: null
            );
            return result;
        }
    }
}