using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow;
using Aruba.Workflow.ArubaWF.WFContract;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSaveOrderCommercialContract : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFSaveOrderCommercialContract_OK()
        {
            /* var contract = new DTO.CommercialContractToProcess
             {
                 ContractCode = "AAA-MANUELE",
                 SavingType = DTO.Enums.CommContractsRequestSavingType.FirstOrder,
                 VersionId = 1
             };
             */
            /* var contract = new DTO.CommercialContractToProcess
             {
                 ContractCode = "01s_migration_21_02",//CRM2017AT0184",
                 SavingType = DTO.Enums.CommContractsRequestSavingType.Renew,
                 VersionId = 1
             };
            */

            var contract = new DTO.CommercialContractToProcess
            {
                ContractCode = "JF-2024-01-03-02",
                SavingType = DTO.Enums.CommContractsRequestSavingType.FirstOrder,
                VersionId = 1
            };
            
            //// {"ContractCode":"P-777","VersionId":4,"SavingType":4}

            var messageBrokerRequest = GetMessageBrokerRequest(contract, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFSaveOrderCommercialContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}