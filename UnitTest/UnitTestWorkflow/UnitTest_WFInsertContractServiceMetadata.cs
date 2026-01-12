using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFInsertContractServiceMetadata : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFInsertContractServiceMetadata_OK()
        {
            CommercialContractServiceMetadata contractServiceMetadata = new CommercialContractServiceMetadata
            {
                ServiceId = 399,
                MetadataItems = new List<CommercialContractServiceMetadataItem>
                {                    
                    new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                    {
                        Key = "Key_test_1",
                        Value = "Value_test_1"
                    },
                    new Aruba.Business.DTO.CommercialContractServiceMetadataItem
                    {
                        Key = "Key_test_2",
                        Value = "Value_test_2"
                    }
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(contractServiceMetadata, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFInsertContractServiceMetadata(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
