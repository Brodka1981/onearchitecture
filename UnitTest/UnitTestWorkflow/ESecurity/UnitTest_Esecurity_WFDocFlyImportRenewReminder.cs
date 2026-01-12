using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Workflow.ESecurity.SubConservation;

namespace UnitTestWorkflow.ESecurity
{
    [TestClass]
    public class UnitTest_Esecurity_WFDocFlyImportRenewReminder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_Esecurity_WFDocFlyImportRenewReminder_OK()
        {
            List<DTO.RemainderInterval> par = new List<DTO.RemainderInterval>() {
              new DTO.RemainderInterval{ Days= 60, IsExpired= false },
              new DTO.RemainderInterval{ Days= 45, IsExpired= false },
              new DTO.RemainderInterval{ Days= 30, IsExpired= false },
              new DTO.RemainderInterval{ Days= 15, IsExpired= false },
              new DTO.RemainderInterval{ Days= 7,  IsExpired= false },
              new DTO.RemainderInterval{ Days= 2,  IsExpired= false },
              new DTO.RemainderInterval{ Days= 1,  IsExpired= true },
              new DTO.RemainderInterval{ Days= 20, IsExpired= true },
              new DTO.RemainderInterval{ Days= 45, IsExpired= true }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(new DTO.RemainderSetup() { Intervals = par }, "ARUBA", "admin-cart@aruba.it");
            

            var workflow = new WFDocFlyImportRenewRemainder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
