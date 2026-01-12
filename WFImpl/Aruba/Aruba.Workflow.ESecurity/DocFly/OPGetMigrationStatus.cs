using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using System;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class OPGetMigrationStatus : OperationBase<Business.DTO.UsernameRequest, Business.DTO.MigrationStatusResponse, NullWorkflowOperationValidator<Business.DTO.UsernameRequest>>
    {
        private readonly DocFlyProvisioningService subConsProvisioningService;

        public OPGetMigrationStatus(Business.DTO.UsernameRequest parameter) : base(parameter)
        {
            string docFlyApiBaseUri = ConfigurationManager.AppSettings["SubConservation.DocFlyApiBaseUri"] ?? "";
            if (!docFlyApiBaseUri.EndsWith("/")) docFlyApiBaseUri += "/";
            subConsProvisioningService = new DocFlyProvisioningService(docFlyApiBaseUri,
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiUserName"] ?? "",
                ConfigurationManager.AppSettings["SubConservation.DocFlyApiPassword"] ?? "", 2);
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        public override void Run()
        {
            try
            {
                var par = Parameter;

                using (var session = subConsProvisioningService.SignIn())
                {
                    var migrationResponse = (session as DocFlySession).GetMigrationStatus(par);

                    if (migrationResponse == null)
                        throw new ApplicationException("GetMigrationStatus return null");

                    if (!migrationResponse.Success)
                        throw new Exception(migrationResponse.ErrorMessage);

                    Result = migrationResponse.Data;
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_DOCFLY_GET_MIGRATION_STATUS.AddPar(e.Message));
            }
        }
    }
}
