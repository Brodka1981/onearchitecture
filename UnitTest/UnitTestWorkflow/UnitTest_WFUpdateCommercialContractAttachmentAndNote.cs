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
    public class UnitTest_WFUpdateCommercialContractAttachmentAndNote : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFUpdateCommercialContractAttachmentAndNote_OK()
        {
            CommercialContractAttachmentAndNote input = new CommercialContractAttachmentAndNote
            {
                ContractId = 380,
                ContractVersionId = 6,
                //Note = "",
                SendMailToCustomer = false,
                Attachments = new List<CommercialContractAttachmentInfo>
                {
                    new CommercialContractAttachmentInfo
                    {
                        Filename = "test.txt",
                        InternalFilename = "test.txt",
                        InternalId = Guid.NewGuid()
                    }
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(input, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFUpdateCommercialContractAttachmentAndNote(messageBrokerRequest);

            //Run workflow
            workflow.Run();

            //Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}