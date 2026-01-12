using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_DcServices_CreateProcessPleskLicense_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateProcessPleskLicense_PleskTermination_OK()
        {
            // Instantiate workflow
            var request = new RequestCreateProcessPleskLicense
            {
                RequestCreateKey = new RequestCreateKey() { 
                
                },
                RequestTerminateKey = new RequestTerminateKey() { 
                    IsCustomerRequest = true,
                    LicenseCode= "PLSK.11167340.0000",
                    ServiceID = 49945,
                    NameTabService = "serverdedicati",
                    OperatorTermination = "10768108@aruba.it"

                },
                PleskMethods = Aruba.Business.ReadModel.Enums.PleskMethods.TerminateKey

            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateProcessPleskLicense(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}