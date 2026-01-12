using Aruba.Interfaces.Model;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdateFlexibleContractCommitment :
        OperationBase<DTO.UpdateFlexibleContractCommitment, RM.UpdateFlexibleContractCommitmentResult, NullWorkflowOperationValidator<DTO.UpdateFlexibleContractCommitment>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateFlexibleContractCommitment(DTO.UpdateFlexibleContractCommitment parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new RM.UpdateFlexibleContractCommitmentResult() { Success = true };

            try
            {
                var modelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                modelInterface.UpdateFlexibleContractCommitment(Parameter.FlexibleContractID, 
                    Parameter.MonthlyCommitment, 
                    Parameter.Note,
                    Parameter.ContractCode,
                    Parameter.OfferCode,
                    Parameter.InvoiceFrequency);
            }
            catch
            {
                Result.Success = false;
                throw;
            }
        }

        public override void Reverse()
        { }
    }
}
