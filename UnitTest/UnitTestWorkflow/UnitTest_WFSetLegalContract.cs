using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFLegalContract;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSetLegalContract : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSetLegalContract_OK()
        {
            // Instantiate workflow
            var request = new CustomerLegalContractSignature
            {
                CompanyCode = "Aruba",
                IdAnagrafica = 10843143,
                IdLogin = 10045522,
                ContractSignatures = new System.Collections.Generic.List<LegalContractSignature>
                {
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_CGC",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    }
                }                
            };            

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSetLegalContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        
    }
}