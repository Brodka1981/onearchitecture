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

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPostPayment : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPostPayment_OK()
        {
            var payment = new DTO.Payment();
            payment.Amount = 2M;
            payment.CompanyCode = "9NET";
            //payment.CurrencyID = 1;
            payment.CurrencyCode = "EUR";
            payment.AuthorizationCode = "7704";
            payment.BankTransactionCode = "";
            payment.PaymentDate = DateTime.Now;
            payment.PaymentTypeCode = "PayPal";
            payment.PostalSlipCheck = "";
            payment.PostalSlipRef = "";
            payment.PostOffice = "2345";
            //payment.ShopCode = "test";
            payment.TransactionID = "test";
            payment.VCC = "test";
            //payment.PaymentStatusID = 1;
            payment.CreditDate = DateTime.Now;
        
            payment.PostalSlipCheck = "";
            payment.PostalSlipRef = "";
         

            List<PaymentOrder> oList = new List<PaymentOrder>();

            PaymentOrder po = new PaymentOrder();

            po.OrderCode = "01/2014/00024";
            po.Amount = 0.01M;
            po.ActiveRebate = 0;
            po.PassiveRebate = 0;


            PaymentOrder po1 = new PaymentOrder();

            po1.OrderCode = "01/2014/00022";
            po1.Amount = 0.99M;
            po1.ActiveRebate = 1M;
            po1.PassiveRebate = 0;

            oList.Add(po);
            oList.Add(po1);
            payment.PaymentOrders = oList;


            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(payment, DefaultCompanyCodeWebSol, DefaultLoginWebSol);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPostPayment_OK";
            //// Instantiate workflow 
            var workflow = new WFPostPayment(messageBrokerRequest);

            //// Run workflow
            workflow.Run();

            //// Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
