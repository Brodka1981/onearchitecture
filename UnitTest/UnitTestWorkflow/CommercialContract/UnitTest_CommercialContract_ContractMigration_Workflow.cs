using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_CommercialContract_ContractMigration_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFInsertContractMigration_OK()
        {
            // Instantiate workflow
            var insertContractMigrationRequest = new InsertCommercialContractMigrationRequest
            {
                ContractCodeMappings = new List<InsertCommercialContractMigrationRequest.ContractCodeMapping>
                {
                    new InsertCommercialContractMigrationRequest.ContractCodeMapping
                    {
                        CurrentContractCode = "ContractCode1",
                        NewContractCode = "ContractCode1New",
                        MigrationDate=DateTime.Today.Date
                    },
                    new InsertCommercialContractMigrationRequest.ContractCodeMapping
                    {
                        CurrentContractCode = "ContractCode2",
                        NewContractCode = null,
                        MigrationDate=null

                    }
                },
                ContractId = 1234,
                NewLoginId = 8634079
            };

            var messageBrokerRequest = GetMessageBrokerRequest(insertContractMigrationRequest, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFInsertContractMigration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCancelContractMigration_OK()
        {
            // Instantiate workflow
            var cancelContractMigrationRequest = new CancelCommercialContractMigrationRequest
            {
                ContractId = 1234
            };

            var messageBrokerRequest = GetMessageBrokerRequest(cancelContractMigrationRequest, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFCancelContractMigration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }



        [TestMethod]
        public void WFCommercialContractFromSAPDeleteRequest_OK()
        {
            // Instantiate workflow
            var deleteSAPRequest = new CommercialContractFromSAPDeleteRequest
            {
                IDRichiesta = 42
            };

            var messageBrokerRequest = GetMessageBrokerRequest(deleteSAPRequest, "Aruba", "op-admin@aruba.it");
            var workflow = new WFCommercialContractFromSAPDeleteRequest(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFMigrateContract_OK()
        {
            // Instantiate workflow
            var migrateContractRequest = new MigrateCommercialContractRequest
            {
                ContractCode = "856",
                MigrateWithAutoRenew = false
            };

            var messageBrokerRequest = GetMessageBrokerRequest(migrateContractRequest, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFMigrateContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFMigrateContractExpired_OK()
        {


            string par_uniqueContextCode = "MigrateExpired";
            int? par_daysInAdvance = 0;
            bool? par_sendMailToCustomer = false;
            bool? par_sendMailToSellers = false;
            bool? par_sendMailToOperators = false;
            int? par_minContractDuration = 0;
           
            var migrateContractExpiredRequest = new WFAutoRenewExpiringContracts_Request()
            {
                uniqueContextCode = par_uniqueContextCode,
                daysInAdvance = par_daysInAdvance,
                sendMailToCustomer = par_sendMailToCustomer,
                sendMailToSellers = par_sendMailToSellers,
                sendMailToOperators = par_sendMailToOperators,
                minContractDuration = par_minContractDuration
            };


            var messageBrokerRequest = GetMessageBrokerRequest(migrateContractExpiredRequest, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFMigrateContractExpired(messageBrokerRequest);
            

            var s = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        [TestMethod]
        public void WFMigrateContractFlexible_OK()
        {
            // Instantiate workflow
            var request = new WFAutoRenewOrdersCommercialContracts_Request();

            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFMigrateContractFlexible(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}