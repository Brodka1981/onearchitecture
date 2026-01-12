using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Workflow.ESecurity;
using Aruba.Workflow.ESecurity.DocFly;

namespace UnitTestWorkflow.ESecurity
{
    [TestClass]
    public class UnitTest_Esecurity_WFDocFlySaveImportSubConservationService : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFDocFlySaveImportSubConservationService_OK()
        {
            var Intervals = new List<int>();
            //Intervals.Add(4);
            Intervals.Add(32);

            var par = new DTO.ESecurity.SaveDocFlyImportSubConservationServiceRequest
            {
                UsernameDocFly = "Test"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(par, "ARUBA", "admin-cart@aruba.it");


            var workflow = new WFDocFlySaveImportSubConservationService(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
