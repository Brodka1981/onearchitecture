using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba;
using Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCancelPaymentOrder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPostCancelPaymentOrder()
        {
            var cancelPaymentOrderRequest = new CancelPaymentOrderSDDRequest();

            cancelPaymentOrderRequest.OrderId = 89393722;

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(cancelPaymentOrderRequest, "Aruba", "10770190@aruba.it");

            //// Instantiate workflow
            var workflow = new WFCancelPaymentOrderSdd(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestWFPostCreateMandateSdd_KO()
        {
            var createMandateRequest = new CreateMandateSddRequest();

            createMandateRequest.Debtor = new CreateMandateSddRequest.CreateMandateDebtor();
            createMandateRequest.Debtor.City = "H501";
            createMandateRequest.Debtor.CountryCode = "IT";
            createMandateRequest.Debtor.FiscalCode = "MSCKVN93D08H501O";
            createMandateRequest.Debtor.Iban = "IT60X0542811101000003456";
            createMandateRequest.Debtor.Name = "Kevin Moschella";
            createMandateRequest.Debtor.Province = "Roma";
            createMandateRequest.Debtor.Type = DebtorType.NaturalPerson;

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(createMandateRequest, "Aruba", "10768536@aruba.it");

            //// Instantiate workflow
            var workflow = new WFPostCreateMandateSdd(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        //end
    }
}