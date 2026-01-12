using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFFiberServiceVoice : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUnitTest_WFFiberServiceVoiceInvoiceCallHistory_OK()
        {
            var parameters = new FiberServiceVoiceInvoiceCallHistoryParameters
            {
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFFiberServiceVoiceInvoiceCallHistory(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFMakeVoiceRecharge_OK()
        {
            var request = new FiberServiceVoiceRechargeRequest
            {
                ServiceId = 2213997,
                PaymentDeviceType = DeviceType.PayPal,
                PaymentDeviceId = 608658,
                RequestId = Guid.NewGuid().ToString(),
                Amount = 20
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFMakeVoiceRecharge(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessVoiceRechargeOrders_OK()
        {
            var request = new ProcessVoiceRechargeOrdersParameters();

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProcessVoiceRechargeOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCreateCustomOrder_OK()
        {
            FiberServiceCreateCustomOrderProduct[] product = new FiberServiceCreateCustomOrderProduct[3];
            FiberServiceCreateCustomOrderProduct prod1 = new FiberServiceCreateCustomOrderProduct { ProductCode = "FIB_IAV_IN", Price = 30 };
            product[0] = prod1;
            FiberServiceCreateCustomOrderProduct prod2 = new FiberServiceCreateCustomOrderProduct { ProductCode = "FIB_IAV_AS", Price = 50 };
            product[1] = prod2;
            FiberServiceCreateCustomOrderProduct prod3 = new FiberServiceCreateCustomOrderProduct { ProductCode = "FIB_FON_RC", Price = 10 };
            product[2] = prod3;

            var request = new FiberServiceCreateCustomOrderRequest
            {
                ServiceId = 2214056,
                AutoPay = true,
                OperatorName = "pippo",
                Products = product
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateCustomOrder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
