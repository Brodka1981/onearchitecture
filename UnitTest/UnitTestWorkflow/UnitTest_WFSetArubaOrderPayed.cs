using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSetArubaOrderPayed : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_DoNotRetrieveOrders()
        {
            // KO senza subtype con ingenico
            var ArubaOrderPayed = new ArubaOrderPayed()
            {
                        OrderId = "53790082",
                        TransactionId = "000000932810000991750000100001",
                        SendMail=false,
                        PaymentType=Aruba.Business.DTO.Enums.ArubaPaymentTypes.Ingenico

            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(ArubaOrderPayed);

            // Instantiate workflow
            var workflow = new Aruba.Workflow.ArubaWF.WFOrderPayment.WFSetArubaOrderPayed(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(!workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

            //--------------------------------------------------------------------------------------------
            // ok con subtype e ingenico
            ArubaOrderPayed = new ArubaOrderPayed()
            {
                OrderId = "53790082",
                TransactionId = "000000932810000991750000100001",
                SendMail = false,
                PaymentType = Aruba.Business.DTO.Enums.ArubaPaymentTypes.Ingenico,
                PaymentSubType = Aruba.Business.DTO.Enums.ArubaPaymentSubTypes.Credit_Card

            };

            // Incapsulate parameter in MessageBrokerRequest
            messageBrokerRequest = GetMessageBrokerRequest(ArubaOrderPayed);

            // Instantiate workflow
            workflow = new Aruba.Workflow.ArubaWF.WFOrderPayment.WFSetArubaOrderPayed(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

            //--------------------------------------------------------------------------------------------
            // ok senza subtype e non ingenico
            ArubaOrderPayed = new ArubaOrderPayed()
            {
                OrderId = "53790105",
                TransactionId = "1999000000000000000001",
                SendMail = false,
                PaymentType = Aruba.Business.DTO.Enums.ArubaPaymentTypes.CartaDiCredito

            };

            // Incapsulate parameter in MessageBrokerRequest
            messageBrokerRequest = GetMessageBrokerRequest(ArubaOrderPayed);

            // Instantiate workflow
            workflow = new Aruba.Workflow.ArubaWF.WFOrderPayment.WFSetArubaOrderPayed(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

            //--------------------------------------------------------------------------------------------
            // ko con subtype non esiste e ingenico
            //ArubaOrderPayed = new ArubaOrderPayed()
            //{
            //    OrderId = "53790106",
            //    TransactionId = "000000932850000995750000100001",
            //    SendMail = false,
            //    PaymentType = Aruba.Business.DTO.Enums.ArubaPaymentTypes.Ingenico,
            //    PaymentSubType = 3

            //};

            //// Incapsulate parameter in MessageBrokerRequest
            //messageBrokerRequest = GetMessageBrokerRequest(ArubaOrderPayed);

            //// Instantiate workflow
            //workflow = new Aruba.Workflow.ArubaWF.WFOrderPayment.WFSetArubaOrderPayed(messageBrokerRequest);

            //// Run workflow
            //workflow.Run();

            //// Test result
            //Assert.IsTrue(!workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

    }
}
