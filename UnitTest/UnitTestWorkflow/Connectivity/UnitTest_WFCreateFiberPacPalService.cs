using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFCreateFiberPacPalService : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCreateFiberPacPalService_OK()
        {
            var request = new CreateFiberPacPalServiceRequest
            {
                RemoteId = "OF-SERVICE-ID",
                ProfileId = 100,
                Kit = "TEST_1",
                Pop = "POP",
                Svlan = 1234,
                Cvlan = 835,
                Ipv4AddressMode = FiberServiceIpv4AddressMode.PublicStatic,
                ProvinceCode = "TO"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateFiberPacPalService(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
