using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFCreateNewContractFlexible : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFUpdateFlexibleContractStatus_OK()
        {
            var cloudContractFlexible = new DTO.UpdateFlexibleContractStatus
            {
                Action = "",
                UserID = 7,
                Reason = "Test"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(cloudContractFlexible);
            var workflow = new WFUpdateFlexibleContractStatus(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.Result.Success, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UnitTest_WFCreateNewContractFlexible_OK()
        {
            DTO.CloudFlexibleContract cloudContractFlexible = new CloudFlexibleContract
            {
                CompanyCode = "ARU",                
                InvoiceFrequency = 1,
                LanguageCode = "IT",
                Login = "11014768@aruba.it",
                Note = "UnitTest",
                OperatorName = "ARUBA\\userdev",
                InitialParameters = JsonSerializer.ObjectToString(new
                {
                    PaymentTypeID = 116,
                    Overdraft = 2500.0f
                })
            };

            var messageBrokerRequest = GetMessageBrokerRequest(cloudContractFlexible);
            var workflow = new WFSaveFlexibleContract(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.Result.Success, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
