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
    public class UnitTest_Esecurity_WFCreateSubConservationServicesDocFlyImport : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateSubConservationServicesDocFlyImport_OK()
        {
            var Intervals = new List<int>();
            //Intervals.Add(4);
            Intervals.Add(32);

            var par = new CreateSubConservationServicesDocFlyImportRequest
            {
                Username = "Test2",
                Email = "g.mancini@terasoftware.it",
                ExpireDate = DateTime.Now.AddDays(30)
            };

            var messageBrokerRequest = GetMessageBrokerRequest(par, "ARUBA", "admin-cart@aruba.it");


            var workflow = new WFCreateSubConservationServicesDocFlyImport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
