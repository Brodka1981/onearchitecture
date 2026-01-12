using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity
{
    public class OPSendMailForConnectivityProvideMigrationCode : OperationBase<DTO.SendMailForConnectivityProvideMigrationCodeRequest, bool, NullWorkflowOperationValidator<DTO.SendMailForConnectivityProvideMigrationCodeRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForConnectivityProvideMigrationCode(DTO.SendMailForConnectivityProvideMigrationCodeRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = true;
        }

        public override void Reverse()
        {
        }
    }
}