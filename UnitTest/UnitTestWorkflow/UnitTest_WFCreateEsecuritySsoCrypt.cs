using Aruba.Workflow.ArubaWF.WFSSO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCreateEsecuritySsoCrypt : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestUnitTest_WFCreateHostingSsoCrypt_OK()
        {
            var ssoRequest = new Aruba.Business.DTO.SsoRequest()
            {
                CompanyCode = DefaultCompanyCode,
                UserName = DefaultLogin,
                SsoType = "esecurity-ca"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(ssoRequest, DefaultCompanyCode, DefaultLogin);
            // Instantiate workflow 
            var workflow = new WFCreateEsecuritySsoCrypt(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}