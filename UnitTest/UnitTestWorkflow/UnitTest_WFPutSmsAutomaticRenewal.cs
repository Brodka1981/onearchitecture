using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFPutSmsAutomaticRenewal
    /// </summary>
    [TestClass]
    public class UnitTest_WFPutSmsAutomaticRenewal : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_EnableSmsAutomaticRenewalByCredit()
        {
            SmsAutomaticRenewalInternal requestDTO = new SmsAutomaticRenewalInternal()
            {
                Company = 1,
                DeviceId = 1905901,
                DeviceType = DeviceType.CreditCard,
                Enable = true,
                ProductFamily = ProductFamily.Other,
                ServiceId = 51257,
                ServiceType = ServiceType.SmsTrendoo,
                UserLogin = "10769628@aruba.it",
                UserType = UserType.Login,
                AddressIp = "95.110.150.87",
                AutoRenewLimit = 250,
                IDVarianteArticolo = 38, //100 SMS
                Quantity = 0,
                OperatorUser = "admin-cart@aruba.it"
            };
            var messageBrokerRequest = GetMessageBrokerRequest(requestDTO);
            var workflow = new WFPutSmsAutomaticRenewal(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_DisableSmsAutomaticRenewal()
        {
            SmsAutomaticRenewalInternal requestDTO = new SmsAutomaticRenewalInternal()
            {
                Company = 1,
                DeviceId = 1905726,
                DeviceType = DeviceType.CreditCard,
                Enable = false,
                ProductFamily = ProductFamily.Other,
                ServiceId = 46414,
                ServiceType = ServiceType.SmsTrendoo,
                UserLogin = "6552063@aruba.it",
                UserType = UserType.Login,
                //AddressIp = "1.2.3.4",
                AutoRenewLimit = 10,
                IDVarianteArticolo = 38 //100 SMS
            };
            var messageBrokerRequest = GetMessageBrokerRequest(requestDTO);
            var workflow = new WFPutSmsAutomaticRenewal(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_DisableSmsAutomaticRenewalKrysto()
        {
            SmsAutomaticRenewalInternal requestDTO = new SmsAutomaticRenewalInternal()
            {
                Company = 1,
                DeviceId = 1905073,
                DeviceType = DeviceType.CreditCard,
                Enable = false,
                ProductFamily = ProductFamily.Other,
                ServiceId = 38910,
                ServiceType = ServiceType.SmsTrendoo,
                UserLogin = null,
                UserType = UserType.Login,
                AddressIp = "1.2.3.4",
                AutoRenewLimit = 200,
                IDVarianteArticolo = 39 //100 SMS
            };
            var messageBrokerRequest = GetMessageBrokerRequest(requestDTO);
            var workflow = new WFPutSmsAutomaticRenewal(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_SendMailForPutSmsAutomaticRenewal()
        {
            var request = new SendMailForPutSmsAutomaticRenewalRequest()
            {
                UserLogin = "10769628@aruba.it",
                ServiceId = 51257, 
                AddressIp = "127.0.0.1",
                SendActivationNotification = true,
                SendDeactivationNotification = true
            };
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSendMailForPutSmsAutomaticRenewal(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
