using System;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using Aruba.Workflow.Sms;
using Aruba.Business.DTO.Enums;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSaveOrderSms : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSaveOrderSms_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new DTO.SmsOrder
            {
                Login = "24884@aruba.it",
                ProductCode = "SMS-50",
                BrandCode = "Aruba",
                SmsProfileId = null
            });

            //messageBrokerRequest.Login = "24884@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFSaveOrderSms(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendMailForOrderSms_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new DTO.SendMailForSmsOrderInfo
            {
                BrandCode = "Aruba",
                CompanyCode = "Aruba",
                CustomerId = 1020984,
                Login = "24884@aruba.it",
                OrderId = 123456,
                Price = 2.5m,
                SmsQuantity = 50,
                SmsProfileId = null
            });

            //messageBrokerRequest.Login = "24884@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            var workflow = new WFSendMailForOrderSms(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}