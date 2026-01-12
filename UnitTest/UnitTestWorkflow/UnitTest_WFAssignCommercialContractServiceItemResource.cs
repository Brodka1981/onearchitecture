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
    public class UnitTest_WFAssignCommercialContractServiceItemResource : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFAssignCommercialContractServiceResources_OK()
        {
            var assignedResources = new List<CommercialContractServiceItemAssignedResource>();
            var item1 = new CommercialContractServiceItemAssignedResource()
            {
                ServiceItemId = 284107,
                ArticleId = 3761,
                Quantity = 2,
                ResourceCode = "9999-9999",
                ResourceIsCustomProduct = false,
                ResourceAssignDate = System.DateTime.Parse("20/12/2022 01:00:00.000")
    };
            var item2 = new CommercialContractServiceItemAssignedResource()
            {
                ServiceItemId = 284108,
                ArticleId = 3242,
                Quantity = 1,
                ResourceCode = "9999-9999",
                ResourceIsCustomProduct = false,
                ResourceAssignDate = DateTime.Now.AddDays(-1).Date
            };
            assignedResources.Add(item1);
            assignedResources.Add(item2);

            DTO.CommercialContractServiceAssignedResources resource = new CommercialContractServiceAssignedResources
            {
                ContractId = 2622,
                ContractVersionId = 3,
                ContractServiceId = 29594,
                LoginId = 9294383,
                AssignedResources = assignedResources
            };

            var messageBrokerRequest = GetMessageBrokerRequest(resource, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFAssignCommercialContractServiceResources(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}