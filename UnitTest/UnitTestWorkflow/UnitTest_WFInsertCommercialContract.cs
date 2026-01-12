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
using Aruba.Workflow.Operator;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFInsertCommercialContract : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFInsertCommercialContract_OK()
        {
            var items1 = new List<CommercialContractServiceItem>();
            var items2 = new List<CommercialContractServiceItem>();

            var item1 = new CommercialContractServiceItem
            {
                ArticleId = 35,
                Description = "item1",
                IsBaseConfig = true,
                ProductCode = null,
                Quantity = 2
            };
            var item2 = new CommercialContractServiceItem
            {
                ArticleId = 35,
                Description = "item2",
                IsBaseConfig = false,
                ProductCode = "TS1",
                Quantity = 3
            };
            var item3 = new CommercialContractServiceItem
            {
                ArticleId = null,
                Description = "item3",
                IsBaseConfig = false,
                ProductCode = "TS2",
                Quantity = 4
            };

            items1.Add(item1);
            items1.Add(item2);
            items2.Add(item3);

            var services = new List<CommercialContractService>();
            var service1 = new CommercialContractService
            {
                Description = "service1",
                Note = "note1",
                PriceMonthly = 1,
                PriceOneTime = 2,
                ServiceArticleId = 1,
                ServiceType = CommercialContractServiceType.DedicatedServer,
                Items = items1
            };
            var service2 = new CommercialContractService
            {
                Description = "service2",
                Note = "note12",
                PriceMonthly = 1,
                PriceOneTime = 2,
                ServiceArticleId = 1,
                ServiceType = CommercialContractServiceType.DedicatedServer,
                Items = items2
            };

            services.Add(service1);
            services.Add(service2);

            var contract = new DTO.CommercialContract
            {
                BillingTypeId = 2,
                BrandId = 2,
                CompanyId = 1,
                ContractCode = "test" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                ContractDate = DateTime.Now,
                ContractDurationMonth = 5,
                IsAutoRenew = false,
                IsDraft = false,
                //Note = "note",
                PaymentTermId = 2,
                RenewDurationMonth = 6,
                ContractServices = services,
                LoginId = 1225985
            };

            var messageBrokerRequest = GetMessageBrokerRequest(contract, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFInsertCommercialContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        [TestMethod]
        public void UnitTest_WFInsertCommercialContract_WrongLogin_KO()
        {
            var items1 = new List<CommercialContractServiceItem>();
            var items2 = new List<CommercialContractServiceItem>();

            var item1 = new CommercialContractServiceItem
            {
                ArticleId = 35,
                Description = "item1",
                IsBaseConfig = true,
                ProductCode = null,
                Quantity = 2
            };
            var item2 = new CommercialContractServiceItem
            {
                ArticleId = 35,
                Description = "item2",
                IsBaseConfig = false,
                ProductCode = "TS1",
                Quantity = 3
            };
            var item3 = new CommercialContractServiceItem
            {
                ArticleId = null,
                Description = "item3",
                IsBaseConfig = false,
                ProductCode = "TS2",
                Quantity = 4
            };

            items1.Add(item1);
            items1.Add(item2);
            items2.Add(item3);

            var services = new List<CommercialContractService>();
            var service1 = new CommercialContractService
            {
                Description = "service1",
                Note = "note1",
                PriceMonthly = 1,
                PriceOneTime = 2,
                ServiceArticleId = 1,
                ServiceType = CommercialContractServiceType.DedicatedServer,
                Items = items1
            };
            var service2 = new CommercialContractService
            {
                Description = "service2",
                Note = "note12",
                PriceMonthly = 1,
                PriceOneTime = 2,
                ServiceArticleId = 1,
                ServiceType = CommercialContractServiceType.DedicatedServer,
                Items = items2
            };

            services.Add(service1);
            services.Add(service2);

            var contract = new DTO.CommercialContract
            {
                BillingTypeId = 2,
                BrandId = 2,
                CompanyId = 1,
                ContractCode = "test" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                ContractDate = DateTime.Now,
                ContractDurationMonth = 5,
                IsAutoRenew = false,
                IsDraft = false,
                //Note = "note",
                PaymentTermId = 2,
                RenewDurationMonth = 6,
                ContractServices = services,
                LoginId = 1448673
            };

            var messageBrokerRequest = GetMessageBrokerRequest(contract, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFInsertCommercialContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}


