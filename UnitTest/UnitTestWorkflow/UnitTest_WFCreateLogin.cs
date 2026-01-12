using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCreateLogin : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateLogin_OK()
        {
            // Create parameter to pass to workflow
            CreateLogin parameter = new CreateLogin
            {
                UserName = "10768550@aruba.it",
                CompanyCode = "ARUBA",
                Password = new Aruba.SecureString(),
                IDAnagrafica = 10846898,
                ClientIP = "::1",
                CustomerCode = "10846898",
                GeneratePassword = false
            };
            parameter.Password.SetClearTextValue("123aruba");

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10768550@aruba.it");

            // Instantiate workflow 
            var workflow = new WFCreateLogin(messageBrokerRequest);

            // Run workflow
            workflow.Run();
            var test = workflow.Result;
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateLoginAdmin_OK()
        {
            // Create parameter to pass to workflow
            CreateLogin parameter = new CreateLogin
            {
                UserName = "10768550@aruba.it",
                CompanyCode = null,
                Password = new Aruba.SecureString(),
                IDAnagrafica = 10846898,
                ClientIP = "::1",
                CustomerCode = null,
                GeneratePassword = false,
                SkipNotification = true
            };
            parameter.Password.SetClearTextValue("123aruba");

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10768550@aruba.it");

            // Instantiate workflow 
            var workflow = new WFCreateLogin(messageBrokerRequest);

            // Run workflow
            workflow.Run();
            var test = workflow.Result;
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }

}

