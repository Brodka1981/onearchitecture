using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPutPayment
    {
        [TestMethod]
        public void TestWFPutPayment_OK()
        {
            
            //var payment = new DTO.Payment();
            //payment.PaymentID = 2;
            //payment.Amount = 2000;
            //payment.CompanyID = 4;
            //payment.CurrencyID = 1;
            //payment.InvoiceReference = "I_102";
            //payment.AuthorizationCode = "A002";
            //payment.BankTransactionCode = "B_002";
            //payment.Description = "test";
            //payment.PayerEmail = "xx@abdc.com";
            //payment.PayerName = "xx";
            //payment.PaymentDate = DateTime.Now;
            //payment.PaymentReason = "test1";
            //payment.PaymentTypeID = 1;
            //payment.PostalSlipCheck = "";
            //payment.PostalSlipRef = "";
            //payment.PostOffice = "2345";
            //payment.ShopCode = "test2";
            //payment.TransactionID = "test2";
            //payment.VCC = "test2";
            //payment.PaymentStatusID = 1;
            //payment.CreditDate = DateTime.Now;

            //// Incapsulate parameter in MessageBrokerRequest
            //var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(payment);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.Login = "TestWFPutPayment_OK";
            //// Instantiate workflow 
            //var workflow = new WFModifyPayment(messageBrokerRequest);

            //// Run workflow
            //workflow.Run();

            //// Test result
            //Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
