using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPUpdateFlexibleContract :
        OperationBase<DTO.UpdateFlexibleContract, RM.UpdateFlexibleContractResult, NullWorkflowOperationValidator<DTO.UpdateFlexibleContract>>
    {

        TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI;
        TECHNO_CLOUD_ModelInterface TechnoCloudMI;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateFlexibleContract(DTO.UpdateFlexibleContract parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new RM.UpdateFlexibleContractResult() { Success = true };

            try
            {

                TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);

                var flexContract = TechnoCloudRMI.GetFlexibleContractById(Parameter.FlexibleContractID);

                if (flexContract != null)
                {
                    using (var transation = new TransactionScope())
                    {
                        //aggiorno il Flexible Contract
                        TechnoCloudMI.UpdateFlexibleContractCommitment(Parameter.FlexibleContractID,
                            Parameter.MonthlyCommitment,
                            Parameter.Note,
                            Parameter.ContractCode,
                            Parameter.OfferCode,
                            Parameter.InvoiceFrequency,
                            Parameter.CommitmentAdjustmentOrderEnabled,
                            Parameter.HideContractInCustomerArea);

                        if (Parameter.PaymentTypeID.HasValue)
                        {
                            //aggiorno il payment type id del Cloud Computing
                            TechnoCloudMI.UpdateCloudComputing(flexContract.IDCloudComputing, Parameter.PaymentTypeID.Value);
                        }

                        transation.Complete();
                    }
                }

            }
            catch(Exception e)
            {
                Result.Success = false;
                throw e;
            }
        }

        public override void Reverse()
        { }
    }
}
