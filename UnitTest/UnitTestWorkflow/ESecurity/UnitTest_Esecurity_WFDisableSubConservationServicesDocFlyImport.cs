using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Workflow.ESecurity;
using Aruba.Workflow.ESecurity.DocFly;
using Aruba.Business.DTO.ESecurity.DocFly;

namespace UnitTestWorkflow.ESecurity
{
    [TestClass]
    public class UnitTest_Esecurity_WFDisableSubConservationServicesDocFlyImport : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFDisableSubConservationServicesDocFlyImport_OK()
        {
            var Intervals = new List<int>();
            //Intervals.Add(4);
            Intervals.Add(32);

            var par = new DisableSubConservationServicesDocFlyImportRequest
            {
                Username = "Test",                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(par, "ARUBA", "admin-cart@aruba.it");


            var workflow = new WFDisableSubConservationServicesDocFlyImport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
