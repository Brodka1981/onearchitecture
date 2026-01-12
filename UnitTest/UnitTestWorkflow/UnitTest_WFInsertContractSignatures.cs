using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFContract;
using Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Interfaces.Common;
using System.Configuration;
using Aruba.Business.DTO.Enums;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFInsertContractSignatures : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFInsertContractSignatures_OK()
        {
            var request = new InsertContractSignaturesRequest()
            {
                CustomerCode = 10931280,
            }; 

            var customerAreaGDPRServiceCode ="CUSTAREA";
            request.SetGDPRContractsConsensusRequest = new SetGDPRContractsConsensusRequest()
            {
                IPAddress = "192.168.0.1",
                ServiceCode = customerAreaGDPRServiceCode,
                Details = new List<GdprContractsConsensusDetail>(),
                Operator = "Username",
                ReferenceId = 10931280,
                ReferenceType = GdprContractsConsensusReferenceType.CustomerId,
            };
             GdprContractsConsensusDetail gdprContractsConsensusDetail = new GdprContractsConsensusDetail();
                gdprContractsConsensusDetail.Consensus = false;
                gdprContractsConsensusDetail.ChannelType = GdprContractsConsensusChannelType.All;
                gdprContractsConsensusDetail.ContractId = 1488;
                request.SetGDPRContractsConsensusRequest.Details.Add(gdprContractsConsensusDetail);
  

            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "10852349@aruba.it");
            var workflow = new WFInsertContractSignatures(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}
