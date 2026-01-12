using Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_ServiceExpiry : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void PostConfiguration()
        {
            //WARNING: Remember to delete the configuration after the test completion
            var postConfiguration = new PostConfiguration
            {
                ProductCode = "AS",
                DefaultLanguageCode = "IT",
                ProductName = "gds",
                ProductType = 1,
                ServiceDataSourceType = 1,
                ServiceDataSourceIdentifier = "sfd",
                UserDataSourceType = 1,
                UserDataSourceIdentifier = "sfdfdf"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postConfiguration);

            // Instantiate workflow 
            var workflow = new WFPostConfiguration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PutConfiguration()
        {
            //WARNING: Remember to delete the configuration after the test completion
            var putConfiguration = new PutConfiguration
            {
                ProductCode = "HS",
                DefaultLanguageCode = "IT",
                ProductName = "HostingEDITTT",
                ProductType = 1,
                ServiceDataSourceType = 1,
                ServiceDataSourceIdentifier = "prova.test",
                UserDataSourceType = 1,
                UserDataSourceIdentifier = "prova.prova"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(putConfiguration);

            // Instantiate workflow 
            var workflow = new WFPutConfiguration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
