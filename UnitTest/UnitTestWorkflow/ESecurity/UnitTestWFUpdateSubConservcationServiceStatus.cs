using Aruba.Business.DTO.ESecurity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.ESecurity
{
    [TestClass]
    public class UnitTestWFUpdateSubConservcationServiceStatus : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFUpdateSubConservcationServiceStatus()
        {
            var impRequest = new UpdateSubConservationServiceStatusRequest()
            {
                ServiceID = 1860287,
                Status = Aruba.Business.DTO.Enums.ServiceStatus.Deactivated
            };

            var request = GetMessageBrokerRequest(impRequest);

            var workflow = new Aruba.Workflow.ESecurity.SubConservation.WFUpdateSubConservationServiceStatus(request);
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.Result.Success, "Workflow failed: {0}", workflow.GetErrorDescription());
        }
    }
}
