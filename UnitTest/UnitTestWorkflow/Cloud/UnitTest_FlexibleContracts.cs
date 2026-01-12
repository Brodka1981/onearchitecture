using System;
using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_FlexibleContracts : UnitTest_Workflow_Base
    {
       /* [TestMethod]
        public void UnitTest_SetFlexibleContract_Cancellation_OK()
        {
            var dto = new DTO.SetFlexibleContractRequest
            {
                changeType = DTO.SetFlexibleContractRequest.ChangeType_Cancellation,
                contractCode = "CC123",
                login = "10769220@aruba.it",
                @ref = new SetFlexibleContractRequest.Ref { id = "CC123" },
                registryId = "10847510"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFSetFlexibleContract_Cancellation(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }*/

        /*[TestMethod]
        public void UnitTest_SetFlexibleContract_Update_OK()
        {
            var dto = new DTO.SetFlexibleContractRequest
            {
                changeType = DTO.SetFlexibleContractRequest.ChangeType_InsertUpdate,
                alertThreshold = null,
                commitment = 5000,
                contractCode = "TEST_ONEARCH_01",
                login = "10769220@aruba.it",
                offerCode = "offer_123456Ab",
                placedOn = DateTime.Now,
                pricing = new DTO.SetFlexibleContractRequest.Pricing { rates = new DTO.SetFlexibleContractRequest.Rates { period = "P3M" } },
                @ref = new SetFlexibleContractRequest.Ref { id = "CC123" },
                registryId = "10847510",
                techContacts = new DTO.SetFlexibleContractRequest.TechContacts
                {
                    email = "s.fantini@fastcode.it",
                    telefono = "+393331122345"
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFSetFlexibleContract_InsertUpdate(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }*/

        [TestMethod]
        public void UnitTest_SetFlexibleContract_Insert_OK()
        {
            var dto = new DTO.SetFlexibleContractRequest
            {
                @ref = new SetFlexibleContractRequest.Ref { id = "1" },
                xCorrelationId = "1",
                contractVersion = "0",
                changeType = DTO.SetFlexibleContractRequest.ChangeType_Created,
                businessPartner = new DTO.SetFlexibleContractRequest.BusinessPartner { 
                    @ref = new SetFlexibleContractRequest.RefBusinessPartner {  
                        commercialContract = new SetFlexibleContractRequest.CommercialContract { 
                            aru = "ARU-1001",
                        login = "10769220@aruba.it"
                        } 
                    } 
                },
                contractCode = "TEST_ONEARCH_01",
                placedOn = DateTime.Now,
                pricing = new DTO.SetFlexibleContractRequest.Pricing { commitment=1000, rates = new DTO.SetFlexibleContractRequest.Rates { period = "P3M" }, paymentTerms = "30" },
                techContacts = new DTO.SetFlexibleContractRequest.TechContacts
                {
                    email = "s.fantini@fastcode.it",
                    phoneNo = "+393331122345"
                },
                monthsContractDuration = null,
                priceListType = "",
                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFSetFlexibleContract_InsertUpdate(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        

        [TestMethod]
        public void UnitTest_WFCheckCommitments_OK()
        {
            var dto = new DTO.CheckCommitments
            {
                BatchSize = 10
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFCheckCommitments(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.Result.Success, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UnitTest_WFActivateFlexibleContracts_OK()
        {
            var cloudContractFlexible = new DTO.ActivateFlexibleContracts
            {

            };

            var messageBrokerRequest = GetMessageBrokerRequest(cloudContractFlexible);
            var workflow = new WFActivateFlexibleContracts(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.Result.Success, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UnitTest_WFResumeOverdraftOrders()
        {
            var cloudContractFlexible = new DTO.ResumeOverdraftOrders
            {
                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(cloudContractFlexible);
            var workflow = new WFResumeOverdraftOrders(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.Result.Success, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
