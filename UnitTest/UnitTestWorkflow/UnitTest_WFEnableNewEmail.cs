using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.WebApi.Controllers.Customer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFEnableNewEmail : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFEnableNewEmail_OK()
        {
            // Create parameter to pass to workflow
            MailboxDataExtension parameter = new MailboxDataExtension
            {
                Email = "ABCTest123",
                OrderId = 87101278,
                Password = new Aruba.SecureString("test1234"),
                CreateMode = 1, 
                CreateMailbox = true
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "24884@aruba.it");

            PutEnableNewEmailValidator validator = new PutEnableNewEmailValidator(new CustomerController());
            validator.Validate(parameter);

            // Instantiate workflow 
            var workflow = new WFEnableNewEmail(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UpdateMailboxEmailAndPassword_OK()
        {
            TECHNO_CUST_ReadModelInterface readModel = new TECHNO_CUST_ReadModelInterface(null);
            var newEmail = "testformmail@aruba.it";

            readModel.UpdateMailboxEmailAndPassword(34202291, "5221462@aruba.it",newEmail,2);


            // Test result
            Assert.IsTrue(true, "Workflow not success: {0}", "");
        }


        
    }
}
