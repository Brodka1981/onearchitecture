using System;
using Aruba;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow;
using Aruba.Workflow.ArubaWF.WFDummy;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFMonitor;
using Aruba.Workflow.ESecurity.WFOrder;
using UnitTest.Common;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCancelUnpaidOrdersScheduled : UnitTest_Workflow_Base
    {
        /// <summary>
        /// WFCreateCompany is a workflow for test purpose only
        ///   it take a parameter of class Company 
        /// </summary>
        [TestMethod]
        public void WFCancelUnpaidOrdersScheduled_OK()
        {
            // Create parameter to pass to workflow
            var unpaidOders = new DTO.CustAreaUnpaidOdersTypeRequest() { OrderType = "SPID", Days = 40 };

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(unpaidOders);

            //var unpaidOders = MockupFactory.GetFakePaymentReminderSetUp();
            //var messageBrokerRequest = GetMessageBrokerRequest(unpaidOders);

            //var x = JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new Aruba.Workflow.ESecurity.WFOrder.WFCancelUnpaidOrdersScheduled(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCancelUnpaidOrders_TEST()
        {
            // Create parameter to pass to workflow
            var unpaidOders = new Aruba.Business.DTO.CustAreaOderRequest() { IDOrders = new System.Collections.Generic.List<int>() };
            unpaidOders.IDOrders.Add(53782864);

            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(unpaidOders);

            //var unpaidOders = MockupFactory.GetFakePaymentReminderSetUp();
            //var messageBrokerRequest = GetMessageBrokerRequest(unpaidOders);

            //var x = JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFCancelUnpaidOrder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void test111()
        {
            // Create parameter to pass to workflow
            var par = new DTO.ESecurity.DocFlyAllineaAnagraficaRequest();
            par.ListUsers = new System.Collections.Generic.List<string>();
            par.ListUsers.Add("arubadev.docfly.user.40595");
            //par.ListUsers.Add("docfly_523162309872606");

            par.ResellerCode = "ARUBA_SPA";
            par.RagioneSociale = "Collina";
            //par.RagioneSociale = "Veguccugo inc.";
            par.Indirizzo = "Via Vecchietti 13";
            par.Cap = "50100";
            par.Comune = "Firenze";
            par.Provincia = "FI";
            par.Stato = "IT";
            par.Email = "roberto.collina@staff.aruba.it";
            //par.Email = "l.battistini@fastcode.it";
            //// Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(par);

            //var unpaidOders = MockupFactory.GetFakePaymentReminderSetUp();
            //var messageBrokerRequest = GetMessageBrokerRequest(unpaidOders);

            //var x = JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow 
            var workflow = new WFUpdateDocFlyCustomerData(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }



        //[TestMethod]
        //public void WFCreateDummy_KO()
        //{
        //    // Create parameter to pass to workflow
        //    var company = new DTO.Dummy() { Name = "Unit test new dummy", PrefixCode = "NCP" };

        //    // Incapsulate parameter in MessageBrokerRequest
        //    var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(company);

        //    // Force this test workflow to return error
        //    messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestError", true);

        //    // Instantiate workflow 
        //    var workflow = new WFCreateDummy(messageBrokerRequest);

        //    // Run workflow
        //    workflow.Run();

        //    // Test result
        //    Assert.IsTrue(!workflow.IsSuccess, "Workflow success");
        //}

        //[TestMethod]
        //public void WFCreateDummy_KO_IsReversed()
        //{
        //    // Create parameter to pass to workflow
        //    var company = new DTO.Dummy() { Name = "Unit test new dummy", PrefixCode = "NCP" };

        //    // Incapsulate parameter in MessageBrokerRequest
        //    var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(company);

        //    // Force this test workflow to return error
        //    messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestError", true);

        //    // Instantiate workflow 
        //    var workflow = new WFCreateDummy(messageBrokerRequest);

        //    // Run workflow
        //    workflow.Run();

        //    // Test result
        //    Assert.IsTrue(!workflow.IsSuccess, "Workflow success");
        //    Assert.IsTrue(workflow.IsReversed, "Workflow not reversed: {0}", workflow.GetReverseErrorDescription());
        //}

        //[TestMethod]
        //public void WFPing_OK()
        //{
        //    // Create parameter to pass to workflow
        //    var stringPar = "Test";

        //    // Incapsulate parameter in MessageBrokerRequest
        //    var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(stringPar);

        //    var json = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

        //    // Instantiate workflow 
        //    var workflow = new WFPing(messageBrokerRequest);

        //    // Run workflow
        //    workflow.Run();

        //    // Test result
        //    Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        //}
    }
}
