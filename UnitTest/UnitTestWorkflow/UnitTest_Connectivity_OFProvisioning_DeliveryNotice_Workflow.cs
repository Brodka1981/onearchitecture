using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using UnitTestWorkflow;

[TestClass]
public class UnitTest_Connectivity_OFProvisioning_DeliveryNotice_Workflow : UnitTest_Workflow_Base
{
    [TestMethod]
    public void WFProcessOFDeliveryCompletionOrderNotice_OK()
    {
        // Instantiate workflow
        var completionOrderNotice = new OFDeliveryCompletionOrderNotice
        {
            ActivationLineAddressNumberSecondary = "SCALA_PALAZZINA",
            AdditionalServiceDeliveries = new List<OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery>
            {
                new OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery
                {
                    SocketDistanceSlot = "ESTENSIONE_IMPIANTO",
                    SocketDistanceMeters = "METRI_TOT",
                    ServiceName = "NOME_SERVIZIO",
                    ResultReasonMessage = "MOTIVAZIONE_SERVIZIO",
                    ResultReasonCode = "CODICE_MOTIVAZIONE_SERVIZIO",
                    DeliveryResult = "ESITO_SERVIZIO"
                }
            },
            CompletionDate = DateTime.Now,
            ResultReasonMessage = "MOTIVAZIONE",
            ResultReasonCode = "CODICE_MOTIVAZIONE",
            DeviceDeliveries = new List<OFDeliveryCompletionOrderNoticeDeviceDelivery>
            {
                new OFDeliveryCompletionOrderNoticeDeviceDelivery
                {
                    DeviceId = "ID_APPARATO_CONSEGNATO",
                    DeviceType = "TIPOLOGIA_APPARATO",
                    ResultReasonMessage = "MOTIVAZIONE_CONSEGNA",
                    ResultReasonCode = "CODICE_MOTIVAZIONE_CONSEGNA",
                    DeliveryResult = "ESITO_CONSEGNA_APPARATO"
                }
            },
            Note = "NOTE",
            NotificationDate = DateTime.Now,
            NotificationId = "ID_NOTIFICA",
            OperatorCode = "CODICE_OPERATORE",
            OrderCodeOF = "CODICE_ORDINE_OF",
            OrderCodeOLO = "CODICE_ORDINE_OLO",
            CompletionResult = "STATO_ORDINE",
            ResourceId = "ID_RISORSA",
            TransportDocument = "DDT",
            ConnectionFo = "COLLEGAMENTO_FO",
            ExtraCost = "COSTO_EXTRA",
            BuildingId = "ID_BUILDING",
            CosCode = "COS"
        };

        MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(completionOrderNotice, "Aruba", "proxyapi-openfiber@aruba.it");
        var workflow = new WFProcessOFDeliveryCompletionOrderNotice(messageBrokerRequest);

        // Run workflow
        workflow.Run();

        // Test result
        Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
    }

    [TestMethod]
    public void WFProcessOFDeliveryRescheduleNotice_OK()
    {
        // Instantiate workflow
        var rescheduleNotice = new OFDeliveryRescheduleNotice
        {
            CustomerName = "NOME_CLIENTE",
            CustomerPhoneNumber = "RECAPITO_TELEFONICO_CLIENTE_1",
            CustomerSecondaryPhoneNumber = "RECAPITO_TELEFONICO_CLIENTE_2",
            CustomerSurname = "COGNOME_CLIENTE",
            RescheduleReasonMessage = "MOTIVAZIONE",
            RescheduleReasonCode = "CODICE_MOTIVAZIONE",
            NewActivationAppointmentDay = DateTime.Now,
            NewActivationAppointmentTime = DateTime.Now,
            Note = "NOTE",
            NotificationDate = DateTime.Now,
            NotificationId = "ID_NOTIFICA",
            OperatorCode = "CODICE_OPERATORE",
            OrderCodeOF = "CODICE_ORDINE_OF",
            OrderCodeOLO = "CODICE_ORDINE_OLO"
        };

        MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(rescheduleNotice, "Aruba", "proxyapi-openfiber@aruba.it");
        var workflow = new WFProcessOFDeliveryRescheduleNotice(messageBrokerRequest);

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
            OrderCodeOLO = "CODICE_ORDINE_OLO",
            NewStatus = "STATO_ORDINE",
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
}