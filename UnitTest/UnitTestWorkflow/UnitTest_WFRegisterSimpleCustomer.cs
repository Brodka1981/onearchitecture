using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFRegisterSimpleCustomer : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFRegisterSimpleCustomer_OK()
        {
            DTO.SimpleCustomer parameter = new DTO.SimpleCustomer()
            {
                ClientIP = "127.0.0.1",
                Email = "a.caselli@fastcode.it",
                MobilePhoneNumber = "12342342323",
                Password = "Test12345!",
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            // Instantiate workflow 
            var workflow = new WFRegisterSimpleCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
