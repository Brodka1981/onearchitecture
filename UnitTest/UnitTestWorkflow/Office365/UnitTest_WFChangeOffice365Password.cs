using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Management;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Office365
{
    /// <summary>
    /// Summary description for UnitTest_WFChangeOffice365Password
    /// </summary>
    [TestClass]
    public class UnitTest_WFChangeOffice365Password : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WF_ChangeOffice365Password()
        {
            var request = new ChangeOffice365Password()
            {
                ServiceID = 2222
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFChangeOffice365Password(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
