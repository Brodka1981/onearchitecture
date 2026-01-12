using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFStopGo
    /// </summary>
    [TestClass]
    public class UnitTest_WFStopGo : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUnitTest_WFProgramStopGo_OK()
        {
            var parameters = new DTO.FiberServiceStopGoRequest
            {
                ServiceId = 123456,
                //StartDate = DateTime.Parse("2022-10-20T05:00:00Z"),
                StartDate = DateTime.Parse("2022-08-01T00:00:00Z"),
                StopDate = DateTime.UtcNow // whatever
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFProgramStopAndGo(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
