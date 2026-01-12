using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateFiberServiceMiseVoucherInfo : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateFiberServiceMiseVoucherInfo_OK()
        {
            var request = new Aruba.Business.DTO.SetFiberServiceMiseVoucherInfoRequest
            {
                ServiceId = 2214019,
                Code = "TEST_" + DateTime.UtcNow.ToString("dd-MM-yyyy"),
                RequestDate = DateTime.UtcNow,
                Note = "Ciao",
                OperatorName = "User"
            };

            var data = GetMessageBrokerRequest(request);

            var workflow = new WFUpdateFiberServiceMiseVoucherInfo(data);
            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
    }
}
