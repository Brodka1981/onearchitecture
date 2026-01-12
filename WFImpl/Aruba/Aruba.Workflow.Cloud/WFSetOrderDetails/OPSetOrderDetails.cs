using System.Configuration;
using Aruba.Interfaces.Cloud.SetOrderDetails;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPSetOrderDetails :
        OperationBase<DTO.SetOrderDetailsRequest, RM.SetOrderDetailsResponse, NullWorkflowOperationValidator<DTO.SetOrderDetailsRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetOrderDetails(DTO.SetOrderDetailsRequest parameter) : base(parameter) { }

        public override void Run()
        {
            var cloudRM = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var technoCommRM = new TECHNO_COMM_ReadModelInterface(UserContext);
            var cloudM = new TECHNO_CLOUD_ModelInterface(UserContext);
            var commRM = new COMM_ReadModelInterface(UserContext);

            if (Parameter.ContractCode == null || Parameter.BillingNotes == null)
            {
                var billingNotesAndContractCode = cloudRM.GetBillingNotesAndContractCodes(Parameter.UserID);
                Parameter.ContractCode = Parameter.ContractCode ?? billingNotesAndContractCode?.ContractCode;
                Parameter.BillingNotes = Parameter.BillingNotes ?? billingNotesAndContractCode?.BillingNotes;
            }

            var tollerance = ConfigurationManager.AppSettings["SetOrderDetailsTollerance"].ToDecimal();
            var setOrderDetailsResult = SetOrderDetailsHelper.SetOrderDetails(Parameter, tollerance, cloudRM, technoCommRM, commRM);
            Result = new RM.SetOrderDetailsResponse
            {
                BillingReportsTotal = setOrderDetailsResult.BillingReportsTotal
            };

            cloudRM.SetCloudComputingC004(Parameter.OrderID, setOrderDetailsResult.C004OrderDetails);
        }

        public override void Reverse()
        { }
    }
}
