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
    public class UnitTest_WFUpdateFiberServiceActivationProblem : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateFiberServiceActivationProblem_OK()
        {
            var request = new Aruba.Business.DTO.FiberServiceActivationProblemRequest
            {
                ServiceId = 2157677,
                FiberServiceActivationProblemTypeIds = null
            };

            var data = GetMessageBrokerRequest(request);

            var workflow = new WFUpdateFiberServiceActivationProblem(data);
            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
    }
}
