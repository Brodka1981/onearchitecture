using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSendCommercialContractOrderInvoicingData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFSendCommercialContractOrderInvoicingData_OK()
        {
            var request = new SendCommercialContractOrderInvoicingDataRequest
            {
                ContractCode = "CONTRACT_CODE",
                Login = "24884@aruba.it",
                OrderServices = new List<CommercialContractAssignedService>
                {
                    new CommercialContractAssignedService
                    {
                        CommContractServiceId = 1,
                        ExpirationDate = DateTime.Now,
                        OrdersInserted = new List<int> { 1 },
                        ServiceDescription = "Description",
                        ServiceId = 1,
                        ServiceType = Aruba.Business.DTO.Enums.CommContractsServiceType.DedicatedServer,
                        StatusId = 1
                    }
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFSendCommercialContractOrderInvoicingData(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
