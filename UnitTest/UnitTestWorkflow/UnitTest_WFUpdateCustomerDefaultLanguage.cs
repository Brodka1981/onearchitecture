using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateCustomerDefaultLanguage : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void WFUpdateCustomerDefaultLanguage_OK()
        {
            var defaultLanguage = new DTO.CustomerDefaultLanguage
            {
                LanguageCode = "it"
            };
            var messageBrokerRequest = GetMessageBrokerRequest(defaultLanguage);


            var workflow = new WFUpdateCustomerDefaultLanguage(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
