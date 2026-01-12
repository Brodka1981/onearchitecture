using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateFiberServiceSourceOrder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateFiberServiceSourceOrder_OK()
        {
            var request = new Aruba.Business.DTO.FiberServiceSourceOrderRequest
            {
                ServiceId = 2157579,
                FiberServiceOrderCustomerTypeId = Aruba.Business.DTO.Enums.FiberServiceOrderCustomerType.Employee
            };

            var data = GetMessageBrokerRequest(request);

            var workflow = new WFUpdateFiberServiceSourceOrder(data);
            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
    }
}
