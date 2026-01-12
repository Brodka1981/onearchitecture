using System;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFGDPRAutoSet : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateServiceOwnerData_OK()
        {
            try
            {
                var messageBrokerRequest = GetMessageBrokerRequest(new AutoSetCustomerServicesContractsOFACTSRequest());

                var workflow = new WFAutoSetCustomerServicesContractsOFACTS(messageBrokerRequest);

                workflow.Parameter.ContractCode = "OFPRO";
                workflow.Parameter.InsertOperatorSystemMarkCode = "";
                workflow.Parameter.MarkIPAddress = "127.0.0.1";
                workflow.Parameter.ServiceCode = "CUSTAREA";
                workflow.Parameter.DefaultLanguage = "it-IT";
                workflow.Parameter.NumInsertParallel = 100;
                workflow.Parameter.MaxDegreeOfParallelism = 10;

                var json = messageBrokerRequest.GetJson();

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            }catch(Exception ex)
            {
                Assert.IsTrue(false, "Workflow not success: {0}", ex.Message);
            }
            
        }
    }
}
