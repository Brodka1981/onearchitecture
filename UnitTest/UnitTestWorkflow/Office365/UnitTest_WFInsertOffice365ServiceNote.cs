using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Management;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFInsertOffice365ServiceNote : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WF_InsertOffice365ServiceNote()
        {
            // Create parameter to pass to workflow
            var createOffice365Note = new CreateOffice365Note()
            {
                ServiceID = 3071,
                Note = "prova " + System.Guid.NewGuid()
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createOffice365Note);

            // Instantiate workflow 
            var workflow = new WFCreateOffice365ServiceNote(messageBrokerRequest);
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
