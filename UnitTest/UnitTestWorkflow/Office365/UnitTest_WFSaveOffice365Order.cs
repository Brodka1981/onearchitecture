using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Order;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSaveOffice365Order : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SaveOffice365Order_First()
        {
            var order = new Office365OrderInternal();
            order.Order = new OrderInternal();

            //order.VoucherCode = "50ever";

            order.Order.CustomerCode = "6486582";
            order.Order.CompanyCode = "ARUBA";
            order.Order.BrandCode = "PLATFORM";
            order.Order.OrderElements = new List<OrderElementInternal>(1);
            order.Order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ProductCode = "MSO365-ESS",
                Quantity = 2,
                Periods = 3
            });

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order);

            messageBrokerRequest.UserContext.UserName = "7421001@aruba.it";

            // Instantiate workflow 
            var workflow = new WFSaveOrderOffice365(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SaveOffice365Order_First_Assign_Domain()
        {
            var order = new Office365OrderInternal();
            order.Order = new OrderInternal();

            var provisioningParameters = new List<OrderElementProvisioningParameter>()
            {
                new OrderElementProvisioningParameter()
                {
                    ParameterName = "Action",
                    ParameterValue = "ORDER-DOMAIN-LICENSE"
                },
                new OrderElementProvisioningParameter()
                {
                    ParameterName = "ServiceID",
                    ParameterValue = "2440"
                }
            };

            order.Order.CustomerCode = "4343176";
            order.Order.CompanyCode = "ARUBA";
            order.Order.BrandCode = "PLATFORM";
            order.Order.OrderElements = new List<OrderElementInternal>(1);
            order.Order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ProductCode = "MSO365-PRE",
                Quantity = 1,
                Periods = 24,
                ProvisioningParameters = provisioningParameters
            });

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order);

            messageBrokerRequest.UserContext.UserName = "1523860@aruba.it";

            // Instantiate workflow 
            var workflow = new WFSaveOrderOffice365(messageBrokerRequest);
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SaveOffice365OrderRenew()
        {
            var order = new Office365OrderInternal();
            order.Order = new OrderInternal();

            order.VoucherCode = "50ever";
            order.Order.CustomerCode = "6685816";
            order.Order.CompanyCode = "ARUBA";
            order.Order.BrandCode = "Aruba";
            order.Order.IdToRenew = 41970;
            order.Order.OrderElements = new List<OrderElementInternal>(1);
            var ProvisioningParameters = new List<OrderElementProvisioningParameter>(1);

            order.Order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ProductCode = "MSO365-ESS",
                Quantity = 1,
                Periods = 1,
                ProvisioningParameters = ProvisioningParameters
            });

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order);

            // Instantiate workflow 
            var workflow = new WFSaveOrderOffice365(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        [TestMethod]
        public void SaveOffice365OrderUpgrade()
        {

            var order = new Office365OrderInternal();
            order.Order = new OrderInternal();

            //order.Order.IdToRenew = 41425;
            //order.VoucherCode = "TREPPP";
            order.Order.CustomerCode = "6483922";
            order.Order.CompanyCode = "Aruba";
            order.Order.BrandCode = "Aruba";
            order.Order.OrderElements = new List<OrderElementInternal>(1);
            order.Order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ProductCode = "MSO365-ESS",
                Quantity = 1,
                Periods = 1,
                ProvisioningParameters = new List<OrderElementProvisioningParameter>
                {
                    new OrderElementProvisioningParameter {
                        ProvisioningTypeID = 0,
                        ParameterName = "Office365Username" ,
                        ParameterValue = "user" + new Random().Next() + "@" + "testX" + new Random().Next() + ".arubaoffice.it"
                    }
                }
            });

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order, "ARUBA", "7418231@aruba.it ");

            // Instantiate workflow 
            var workflow = new WFSaveOrderOffice365(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        [TestMethod]
        public void Test()
        {
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"6480093\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"MSO365-ESS\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"Office365Username\",\"ParameterValue\":\"test999@gfdf.arubaoffice.it\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"MSO365-GENR\",\"IsSigned\":true},{\"ContractCode\":\"MSO365-VESS\",\"IsSigned\":true},{\"ContractCode\":\"MSO365-MSCLOUD\",\"IsSigned\":true}]}}";

            var order = JsonSerializer.StringToObject<Office365OrderInternal>(json);

            var messageBrokerRequest = GetMessageBrokerRequest(order, "ARUBA", "1523860@aruba.it");

            messageBrokerRequest.UserContext.UserName = "1523860@aruba.it";

            // Instantiate workflow 
            var workflow = new WFSaveOrderOffice365(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;
        }

        [TestMethod]
        public void SendMailForOrderOffice()
        {
            //var par = new Aruba.Business.DTO.SendMailForOrderInfo();
            //par.IDOrder = 123456;
            //par.CustomerID = 6485412;
            //par.ServiceID = 123456789;
            //par.OrderVatValue = 2;
            //par.ListOfProducts = new List<Aruba.Business.DTO.ProductInfo>()
            //    {
            //        new Aruba.Business.DTO.ProductInfo(){
            //            Articles = new Aruba.Business.DTO.ArticlesInfo()
            //        }
            //    };
            //par.IsRenewal = false;

            var paramStr = "{\"IDOrder\":53785139,\"PaymentID\":null,\"CustomerID\":6485760,\"OrderVatValue\":22.0,\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[{\"Key\":\"Office365Username\",\"Value\":\"testX828169673.arubaoffice.it\"}],\"Description\":\"Office 365 - Business Essentials\",\"ParentRowID\":0,\"Prices\":[{\"Type\":3,\"Value\":4.99,\"PaymentType\":3}],\"ProductID\":3057,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"MSO365-ESS\",\"ParentProductCode\":null,\"IsRenew\":true}]},\"Attributes\":null,\"ParentProductDescription\":null,\"ParentProductID\":0,\"Selected\":false,\"Price\":4.99,\"PriceFormatValue\":\"4\",\"PriceFormatDecimalValue\":\".99\",\"PaymentType\":\"3\",\"Quantity\":1,\"OrderProductID\":0,\"BundlePackageID\":0}],\"IsRenewal\":true,\"ServerName\":null,\"VoucherDetails\":null,\"ServerID\":null,\"ServiceID\":41970}";

            var par = Newtonsoft.Json.JsonConvert.DeserializeObject<Aruba.Business.DTO.SendMailForOrderInfo>(paramStr);

            var messageBrokerRequest = GetMessageBrokerRequest(par);
            var workflow = new Aruba.Workflow.Office365.Schedulers.WFSendMailForOrder(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            workflow.Run();

            var result = workflow.Result;
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}