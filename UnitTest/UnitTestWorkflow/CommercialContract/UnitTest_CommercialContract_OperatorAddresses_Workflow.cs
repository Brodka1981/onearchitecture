using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_CommercialContract_OperatorAddresses_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFInsertOperatorAddress_OK()
        {
            // Instantiate workflow 
            var operatorAddress = new CommercialContractOperatorAddressInfo
            {
                Email = "test@test.it",
                IsCustomerCare = true,
                IsOperator = true,
                IsAccounting = true,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(operatorAddress, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFInsertOperatorAddress(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFUpdateOperatorAddress_OK()
        {
            // Instantiate workflow 
            var operatorAddress = new CommercialContractOperatorAddressInfo
            {
                OperatorAddressId = 3,
                Email = "test2@test.it",
                IsCustomerCare = true,
                IsOperator = true,
                IsAccounting = true,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(operatorAddress, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFUpdateOperatorAddress(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDeleteOperatorAddress_OK()
        {
            // Instantiate workflow 
            var operatorAddressToDelete = new DeleteOperatorAddressRequest
            {
                OperatorAddressId = 10
            };

            var messageBrokerRequest = GetMessageBrokerRequest(operatorAddressToDelete, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFDeleteOperatorAddress(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
