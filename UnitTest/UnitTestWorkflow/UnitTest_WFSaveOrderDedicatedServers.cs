using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.WFOrder;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using System.Linq;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSaveOrderDedicatedServers : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSaveOrderDedicatedServers_OK()
        {
            var order = MockupFactory.GetFakeOrder();

            var messageBrokerRequest = GetMessageBrokerRequest(order);

            //messageBrokerRequest.Login = "24884@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            messageBrokerRequest = JsonSerializer.StringToObject<MessageBrokerRequest>("{\"IsAsync\":false,\"MessageId\":null,\"ParentMessageId\":null,\"WorkflowClassAssembly\":\"Aruba.Workflow.ArubaWF.DcServices\",\"WorkflowClassName\":\"Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSaveOrderDedicatedServers\",\"QueueConfigName\":\"DcServicesFast\",\"WorkflowParameters\":[{\"Name\":\"DedicatedServerOrder\",\"Value\":{\"$type\":\"Aruba.Business.DTO.DedicatedServerOrder, Aruba.Business.DTO\",\"CustomerID\":7298533,\"Duration\":1,\"PaymentID\":null,\"IsRenewal\":false,\"ServerName\":null,\"ServerID\":null,\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[],\"Description\":\"STANDARD 2.6 – Hardware\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":44.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":4263,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"OS\"}],\"Description\":\"Linux CentOS 64bit\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":1316,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"Plesk 12 Web Admin Edition (10 domini)\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2862,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"}],\"Description\":\"Hard Disk SATA 3.5\\\" 7.2k rpm 4 TB\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":9.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2901,\"Quantity\":2,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"ElementType\",\"Value\":\"SIBandaDefault\"},{\"Key\":\"ElementType\",\"Value\":\"PACKAGE_ARTICLE\"}],\"Description\":\"100 Mb/s flat\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2583,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false}]},\"Attributes\":[{\"Key\":\"Bundle_PackageID\",\"Value\":\"418\"},{\"Key\":\"Order_ProductID\",\"Value\":\"35\"}],\"ParentProductDescription\":null,\"ParentProductID\":2967,\"Selected\":false,\"Price\":53.0000,\"PriceFormatValue\":\"53\",\"PriceFormatDecimalValue\":\".00\",\"PaymentType\":\"Monthly\",\"Quantity\":0,\"OrderProductID\":35,\"BundlePackageID\":418}],\"LoginAttributes\":null,\"OrderAttributes\":[{\"Key\":\"AliquotaIVA\",\"Value\":\"22\"}],\"Signatures\":null,\"AdditionalCost\":null,\"AdditionalCostDuration\":0,\"SendMail\":true,\"OrderVatValue\":22}}],\"ReferenceId\":null,\"ReferenceValue\":null,\"ClientIP\":\"::1\",\"AppName\":\"OneCartV2.DedicatedServer\",\"SessionID\":\"9240ebbc-8463-46de-bf9a-4f3b852434d2\",\"RequestID\":\"000b546a-edb5-4d64-94be-b10c73e5e759\",\"Controller\":\"Order\",\"Action\":\"PostOrderDedicatedServers\",\"Version\":\"1\",\"UserContext\":{\"UserID\":null,\"UserName\":\"7421815@aruba.it\",\"UserStatus\":1,\"Provider\":null,\"ProviderLogin\":null,\"SubjectID\":null,\"SubjectCode\":\"7298533\",\"SubjectTypeID\":4,\"SubjectType\":4,\"SubjectStatusID\":1,\"CompanyID\":1,\"CompanyCode\":\"ARUBA\",\"CompanyTypeID\":2,\"CompanyType\":2,\"CompanyStatusID\":1,\"CompanyCompatibilityLevelId\":2,\"CompanyCompatibilityLevel\":2,\"CompanyCerberoCompanyId\":1,\"ParentCompanyBrandID\":null,\"ParentCompanyBrandCode\":null,\"IDAnagraficaTechnorail\":7298533,\"IDLoginTechnorail\":7526141,\"UseCache\":true},\"Login\":\"7421815@aruba.it\",\"CompanyID\":1}");
            var workflow = new WFSaveOrderDedicatedServers(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

            var mailInfo = MockupFactory.GetFakeMailForOrderInfo();

            var messageBrokerRequestMail = GetMessageBrokerRequest(mailInfo);

            //messageBrokerRequestMail.Login = "24884@aruba.it";
            //messageBrokerRequestMail.ClientIP = "188.188.188.188";
            var workflowMail = new WFSendMailForOrder(messageBrokerRequestMail);

            // Run workflow
            workflowMail.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflowMail.GetErrorDescription());

        }

        [TestMethod]
        public void WFSaveOrderDedicatedServers_NEW()
        {
            var readModelInterface = new COMM_ReadModelInterface(null);

            var dedicatedServerOrder = readModelInterface.MapOrderToDedicatedServerOrder(MockupFactory.GetFakeDedicatedServerOrderInternal().Order).DedicatedServerOrder;

            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(dedicatedServerOrder);

            messageBrokerRequest.UserContext = new Aruba.Interfaces.Common.UserContext
            {
                UserName = "170044@aruba.it"
            };
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFSaveOrderDedicatedServers(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSaveOrderDedicatedServers_NEW2()
        {
            var readModelInterface = new COMM_ReadModelInterface(null);

            var orderElements = new List<OrderElementInternal>();


            orderElements.Add(new OrderElementInternal
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 12,
                ProductCode = "BASIC1_2",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElementInternal
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "TS1",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElementInternal
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 0,
                ProductCode = "BF1Bis",
                ProvisioningParameters = null,
                Quantity = 1
            });
            orderElements.Add(new OrderElementInternal
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "MR3",
                ProvisioningParameters = null,
                Quantity = 1
            });


            var order = new OrderInternal
            {
                CustomerCode = "4342354",
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                OrderElements = orderElements
            };


            var dedicatedServerOrder = readModelInterface.MapOrderToDedicatedServerOrder(order).DedicatedServerOrder;

            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(dedicatedServerOrder);

            messageBrokerRequest.UserContext = new Aruba.Interfaces.Common.UserContext
            {
                UserName = "170044@aruba.it"
            };
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFSaveOrderDedicatedServers(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSaveOrderDedicatedServers_NEW3()
        {
            var readModelInterface = new COMM_ReadModelInterface(null);

            var orderElements = new List<OrderElementInternal>();

            orderElements.Add(new OrderElementInternal
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 6,
                ProductCode = "STD2_9_22B",
                ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                Quantity = 1
            });
            orderElements.Add(new OrderElementInternal
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 6,
                ProductCode = "TS1",
                ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                Quantity = 1
            });
            orderElements.Add(new OrderElementInternal
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 6,
                ProductCode = "BF20",
                ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                Quantity = 1
            });

            var order = new OrderInternal
            {
                CustomerCode = "10847625",
                OrderElements = orderElements,
                ContractSignatures = new List<LegalContractSignature>()                
            };

            var dedicatedServerOrder = readModelInterface.MapOrderToDedicatedServerOrder(order).DedicatedServerOrder;

            dedicatedServerOrder.PriceListCode = "DCSERVICE_22C";

            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(dedicatedServerOrder);

            messageBrokerRequest.UserContext = new Aruba.Interfaces.Common.UserContext
            {
                UserName = "10769335@aruba.it"
            };
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFSaveOrderDedicatedServers(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WKSendMailForOrder_OK()
        {
            var mailInfo = MockupFactory.GetFakeMailForOrderInfo();

            var messageBrokerRequest = GetMessageBrokerRequest(mailInfo);
            
            //messageBrokerRequest.Login = "24884@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFSendMailForOrder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void GetDedicatedServerRaidConfig()
        {
            var UserContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

            var sid = 50271;

            var list = technoServReadModelInterface.GetDedicatedServerRaidConfigs(sid);

            // Test result
            Assert.IsTrue(list.Any(), "Config Raid not found");
        }

        [TestMethod]
        public void InsertDedicatedServerRaidConfig_OK()
        {
            var UserContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

            var sid = 50271;
            int? hddid = null;
            string deschdd = "unittest-disk";
            var q = 2;
            var rid = 99;

            technoServModelInterface.InsertDedicatedServerRaidConfig(sid, hddid, q, rid, deschdd);

            var list = technoServReadModelInterface.GetDedicatedServerRaidConfigs(sid);

            // Test result
            Assert.IsTrue(list.Any(x => x.HddArticleId == hddid && x.Quantity == q && x.RaidType == (ReadModel.Enums.RaidConfigurationType)rid), "Insert Raid not success");
        }


        [TestMethod]
        public void UpdateDedicatedServerRaidConfig_OK()
        {
            var UserContext = GetUserContext("ARUBA", "admin-infrastructure@aruba.it");
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

            var sid = 50271;
            int? hddid = null;
            string deschdd = "unittest-disk";
            var q = 4;
            var rid = 3;

            technoServModelInterface.UpdateDedicatedServerRaidConfig(sid, hddid, q, rid, deschdd);

            var list = technoServReadModelInterface.GetDedicatedServerRaidConfigs(sid);

            // Test result
            Assert.IsTrue(list.Any(x => x.HddArticleId == hddid && x.Quantity == q && x.RaidType == (ReadModel.Enums.RaidConfigurationType)rid), "Update Raid not success");
        }
    }
}
