using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System.Configuration;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.WFOrder;
using System.Net;
using Aruba.Workflow.ESecurity.DocFly;
using Aruba.Business.DTO.ESecurity;
using System.Collections.Generic;
using Aruba.Workflow.ESecurity.SubConservation;
using Aruba.Workflow.ESecurity.Spid;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;

namespace UnitTestWorkflow.ESecurity
{

    [TestClass]
    public class UnitTest_ProcessESecurityOrders : UnitTest_Workflow_Base
    {

        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "SubConservation")]
        public void WFProcessSubConservationOrders()
        {
            //Gestione TLS
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            // see Test Output for detailed execution information   
            var request = GetMessageBrokerRequest(new ProcessESecurityOrdersRequest());

            var workflow = new WFProcessSubConservationOrders(request)
            {
                //OnExecuteWorkflow = WFProcessESecurityOrdersOnExecuteWorkflow
            };
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.IsSuccess, "Workflow failed: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "Spid")]
        public void WFProcessSpidOrders()
        {
            // see Test Output for detailed execution information   
            var request = GetMessageBrokerRequest(
                new ProcessSpidOrders() { AfterDaysToBlock = 4 });

            var workflow = new WFProcessSpidOrders(request);
            workflow.OnExecuteWorkflow = WFProcessESecurityOrdersOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.IsSuccess, "Workflow failed: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "Spid")]
        public void WFSpidAutoRenew()
        {
            // sostituire il thumbprint con uno installato in locale in caso di errore
            var request = GetMessageBrokerRequest(new SpidOrderToRenew());
            var workflow = new WFSpidAutoRenew(request);
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.IsSuccess, "Workflow failed: {0}", workflow.GetErrorDescription());
        }


        private MessageBrokerResponse WFProcessESecurityOrdersOnExecuteWorkflow(MessageBrokerRequest request)
        {
            if (request.WorkflowParameters == null) return null;
            if (request.WorkflowParameters.Count < 1) return null;

            var sendNotificationParam = request.WorkflowParameters[0].Value as PostNotificationEvent;
            if (sendNotificationParam == null) return null;
            var nestedBrokerRequest = GetMessageBrokerRequest(sendNotificationParam);

            Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent sendNotification
                = new Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent(nestedBrokerRequest);
            sendNotification.Run();

            return null;
        }

        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "SubConservation")]
        public void WFGetInfoAzienda()
        {
           var par = new GetInfoAziendaRequest();
            par.username = "docfly_10776634";

            // see Test Output for detailed execution information   
            var request = GetMessageBrokerRequest(par);

            var workflow = new WFGetInfoAzienda(request);
            workflow.OnExecuteWorkflow = WFProcessESecurityOrdersOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.IsSuccess, "Workflow failed: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "SubConservation")]
        public void WFGetQuota()
        {
            var par = new UsernameRequest
            {
                Username = "docfly_10776634"
            };

            // see Test Output for detailed execution information   
            var request = GetMessageBrokerRequest(par);

            var workflow = new WFGetQuota(request);
            workflow.OnExecuteWorkflow = WFProcessESecurityOrdersOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.IsSuccess, "Workflow failed: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "SubConservation")]
        public void WFSetStatus()
        {
            var par = new UpdateSubConservationServiceStatusRequest
            {
                ServiceID = 2221712,
                Status = Aruba.Business.DTO.Enums.ServiceStatus.ToBeActivated

            };

            // see Test Output for detailed execution information   
            var request = GetMessageBrokerRequest(par);

            var workflow = new WFUpdateSubConservationServiceStatus(request);
            workflow.OnExecuteWorkflow = WFProcessESecurityOrdersOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.IsSuccess, "Workflow failed: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "SubConservation")]
        public void WFUpdateData( )
        {
            // Create parameter to pass to workflow
            var par = new DocFlyAllineaAnagraficaRequest();
            par.ListUsers = new List<string>();
            par.ListUsers.Add("docfly_10776634");
            par.Cap = "00110";

            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(par);

            // Instantiate workflow 
            var workflow = new WFUpdateDocFlyCustomerData(messageBrokerRequest);
            
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        [TestProperty("Application", "OneArchitecture")]
        [TestProperty("Release", "NewArchCartESec")]
        [TestProperty("ESecurity", "Spid")]
        public void WFCancelUnpaidOrder()
        {
            var par = new CustAreaOderRequest()
            {
                IDOrders = new System.Collections.Generic.List<int>() { 53792635 }
            };

            // see Test Output for detailed execution information   
            var request = GetMessageBrokerRequest(par);

            var workflow = new WFCancelUnpaidOrder(request);
            workflow.OnExecuteWorkflow = WFProcessESecurityOrdersOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsTrue(workflow.IsSuccess, "Workflow failed: {0}", workflow.GetErrorDescription());
        }



    }
}
