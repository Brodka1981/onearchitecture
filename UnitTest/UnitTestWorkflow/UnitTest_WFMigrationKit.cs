using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Aruba.Workflow.Connectivity.MigrationKit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{

    [TestClass]
    public class UnitTest_WFMigrationKit : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFExportEligibleFiberServices_OK()
        {
            var request = new MigrationKitEligibleFiberServicesParameters
            {
                ProviderId = 1,
                ProvinceCode = "MI"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFExportEligibleFiberServices(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDeleteMigrationList_OK()
        {
            var request = new MigrationKitDeleteListRequest
            {
                ListId = 10
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDeleteMigrationList(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFStartMigration_OK()
        {
            var request = new MigrationKitStartMigrationRequest
            {
                ListId = 11
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFStartMigration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFReserveVlan_OK()
        {
            var request = new MigrationKitReserveVlanParameters
            {
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFReserveVlan(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProvisionOpenFiber_OK()
        {
            var request = new MigrationKitProvisionOpenFiberParameters
            {
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProvisionOpenFiber(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessOFDeliveryStatusUpdateNotice_OK()
        {
            // Instantiate workflow
            var statusUpdateNotice = new OFDeliveryStatusUpdateNotice()
            {
                StatusReasonMessage = "MOTIVAZIONE",
                StatusReasonCode = "CODICE_MOTIVAZIONE",
                CustomerName = "NOME_CLIENTE",
                CustomerPhoneNumber = "RECAPITO_TELEFONICO_CLIENTE",
                CustomerSurname = "COGNOME_CLIENTE",
                DeviceReturns = new List<OFDeliveryStatusUpdateNoticeDeviceReturn>
                {
                    new OFDeliveryStatusUpdateNoticeDeviceReturn
                    {
                        DeviceId = "ID_APPARATO",
                        DeviceType = "TIPOLOGIA_APPARATO",
                        ResultReasonMessage = "MOTIVAZIONE_RITIRO",
                        ResultReasonCode = "CODICE_MOTIVAZIONE_RITIRO",
                        ReturnResult = "ESITO_RITIRO_APPARATO"
                    }
                },
                GponAttestation = "GPON_DI_ATTESTAZIONE",
                NewActivationAppointmentDay = DateTime.Now,
                NewActivationAppointmentTime = DateTime.Now,
                Note = "NOTE",
                NotificationDate = DateTime.Now,
                NotificationId = "ID_NOTIFICA",
                OperatorCode = "CODICE_OPERATORE",
                OrderCodeOF = "CODICE_ORDINE_OF",
                OrderCodeOLO = "ARU_WO3511", // ----
                NewStatus = "8", // --- 8 Modified, 9 ModifiedKO
                PinCode = "PIN_INTERVENTO_A_VUOTO",
                ServiceId = "ID_SERVIZIO",
                UnsuspensionFlag = "FLAG_DESOSPENSIONE",
                ConnectionFo = "COLLEGAMENTO_FO",
                ExtraCost = "COSTO_EXTRA",
                Vlans = new List<OFDeliveryStatusUpdateNoticeVlanInfo>
                {
                    new OFDeliveryStatusUpdateNoticeVlanInfo
                    {
                        CustomerVlanId = "CUSTOMER_VLAN",
                        ServiceVlanId = "SERVICE_VLAN",
                        UserVlanId = "USER_VLAN"
                    }
                }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(statusUpdateNotice, "Aruba", "proxyapi-openfiber@aruba.it");
            var workflow = new WFProcessOFDeliveryStatusUpdateNotice(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProvisionAcs_OK()
        {
            var request = new MigrationKitProvisionAcsParameters
            {
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProvisionAcs(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFFinalization_OK()
        {
            var request = new MigrationKitFinalizationParameters
            {
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFFinalization(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
