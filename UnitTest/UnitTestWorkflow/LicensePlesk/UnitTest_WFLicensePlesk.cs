using DTO = Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.DcServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.Operator;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFLicensePlesk : UnitTest_Workflow_Base
    {
        

        [TestMethod]
        public void UnitTest_WFExecProcessPleskLicense()
        {
            int? maxDataToProcess = null;            

            var request = new DTO.WFExecProcessPleskLicense_Request { Limit=maxDataToProcess};
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");
            var workflow = new WFExecProcessPleskLicense(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UnitTest_WFSyncPleskComunicazioniLicenze()
        {
            int  maxCommunicationsToProcess = 200;
            DateTime minDateToProcess = new DateTime(2021, 11, 26);
            int processingLatencyDays = 30;

            var request = new DTO.WFSyncPleskComunicazioniLicenze_Request { MaxCommunicationsToProcess = maxCommunicationsToProcess, MinDateToProcess = minDateToProcess, ProcessingLatencyDays = processingLatencyDays };
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");
            var workflow = new WFSyncPleskComunicazioniLicenze(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void UnitTest_WFElaboraServerDedicatiRichiestePleskLicenses()
        {
            //int? maxDataToProcess = null;

            var request = new DTO.WFElaboraServerDedicatiRichiestePleskLicenses_Request {};
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");
            var workflow = new WFElaboraServerDedicatiRichiestePleskLicenses(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void UnitTest_WFSendEmailPleskLicenses()
        {
            //int? maxDataToProcess = null;

            //var request = new DTO.PleskLicensesServerDedicatiSendEmailRequest {
            //    CodiceLicenza = "PLSK.11773709.0000",
            //    EmailCliente = "c.corvino@fastcode.it",
            //    IDLicenzaMadre = 70605,
            //    IDOrdine = 93084701,
            //    IDServizio = 51773,
            //    TabServizio = "serverdedicati"
            //};
            //var request = new DTO.PleskLicensesServerDedicatiSendEmailRequest
            //{
            //    CodiceLicenza = "PLSK.11773709.0000",
            //    EmailCliente = "d.clementi@fastcode.it",
            //    IDLicenzaMadre = 70605,
            //    IDOrdine = 95110152,
            //    IDServizio = 52124,
            //    TabServizio = "serverdedicati"
            //};

            var request = new DTO.PleskLicensesServerDedicatiSendEmailRequest
            {
                CodiceLicenza = "PLSK.11773709.0000",
                EmailCliente = "d.fraschini@fastcode.it",
                IDLicenzaMadre = 70605,
                IDOrdine = 99259217,
                IDServizio = 52555,
                TabServizio = "serverdedicati"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");
            //var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "10770942@aruba.it");
            var workflow = new WFSendEmailPleskLicenses(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void UnitTest_WFPleskLicensesELS()
        {
            var request = new DTO.WFPleskLicensesELS_Request { MaxDataToProcess = null };
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");
            //var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "10770942@aruba.it");
            var workflow = new WFPleskLicensesELS(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        
    }
}
