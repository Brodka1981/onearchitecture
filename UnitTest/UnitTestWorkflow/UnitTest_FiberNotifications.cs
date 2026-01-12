using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_FiberNotifications : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFNotifyFiberGenericEventToCustomer_OK()
        {
            // Instantiate workflow
            var operationInfo = new FiberGenericEventCustomerNotification
            {
                OrderId = 87119267,
                ServiceId = 2213243,
                EventType = Aruba.Business.DTO.Enums.FiberServiceEventType.LineDeactivated,
                EventId = Guid.NewGuid().ToString(),
                ReasonCode = "B06",
                ActivationAppointmentDate = DateTime.UtcNow
                //ReasonCode = "D04"
                //ReasonCode = "D05"
                //ReasonCode = "D02"
                //ReasonCode = "D07"
                //ReasonCode = "D03"
                //ReasonCode = "D06"
                //ReasonCode = "D08"
                //ReasonCode = "D09"
                //ReasonCode = "D10"
                //ReasonCode = "D27"
                //ReasonCode = "D11"
                //ReasonCode = "C05"
                //ReasonCode = "C09"
                //ReasonCode = "C10"
                //ReasonCode = "C11"
                //ReasonCode = "C13"
                //ReasonCode = "D25"
                //ReasonCode = "D26"
                //ReasonCode = "C12"
                //ReasonCode = "C32"
                //ReasonCode = "C30"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberGenericEventToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberOrderProcessingEventToCustomer_OK()
        {
            // if (!System.Net.ServicePointManager.SecurityProtocol.HasFlag(System.Net.SecurityProtocolType.Tls12))
            // {
            //     System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
            // }

            // Instantiate workflow
            var operationInfo = new FiberOrderProcessingEventCustomerNotification
            {
                EventType = Aruba.Business.DTO.Enums.FiberServiceEventType.LineResumed,
                OrderId = 87102717,
                ServiceId = 2211891
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberOrderProcessingEventToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendMailForOrderConnectivity_OK()
        {
            // Instantiate workflow
            var operationInfo = new SendMailForConnectivityOrderInfo
            {
                OrderId = 87101802,
                OrderDate = DateTime.Now,
                ServiceId = 2211810
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFSendMailForOrderConnectivity(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberContactDataChangeToCustomer_OK()
        {
            // Instantiate workflow
            var operationInfo = new FiberContactDataChangeCustomerNotification
            {
                ServiceId = 2211891
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberContactDataChangeToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyConnectivityOrderAutoPay_OK()
        {
            // Instantiate workflow
            var operationInfo = new ConnectivityOrderAutoPayNotification
            {
                OrderId = 87110292, //87110253,
                IsSuccess = false
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyConnectivityOrderAutoPay(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyDocumentStatusChangeToCustomer_OK()
        {
            // Instantiate workflow
            var operationInfo = new FiberDocumentStatusChangeCustomerNotification
            {
                CustomerDocumentId= 1167,
                ValidationStatus = Aruba.Business.DTO.Enums.CustomerDocumentValidationStatus.Valid,
                MISEStatus = CustomerDocumentMISEStatus.ProcessCompleted
                //RejectionReasonDescription = Aruba.Business.DTO.Enums.CustomerDocumentRejectionReason.Unreadable.ToString()
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberDocumentStatusChangeToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyDocumentMISEStatusChangeToCustomer_OK()
        {
            // Instantiate workflow
            var operationInfo = new FiberDocumentStatusChangeCustomerNotification
            {
                CustomerDocumentId = 339,
                MISEStatus = CustomerDocumentMISEStatus.DocumentsUploaded
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberDocumentStatusChangeToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyOFDeliveryProblemToOperator_OK()
        {
            var parameters = new OFDeliveryProblemOperatorNotification
            {
                ServiceId = 123,
                EventType = Aruba.Business.DTO.Enums.FiberServiceEventType.ActivationSuspended,
                OrderCodeOLO = "ARU_87101970",
                ReasonCode = "D05",
                ReasonMessage = "Irreperibilità cliente on-field",
                PinCode = "0243kdds2",
                Note = "nessuno presente all'appuntamento",
                NotificationDate = DateTime.Now,
                IsMigrationEvent = false
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyOFDeliveryProblemToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyFiberUnpaidRenewToOperator_OK()
        {
            var parameters = new FiberUnpaidRenewOperatorNotification
            {
                ServiceId = 2212050,
                OrderId = 87113994,
                ProcessingSessionId = "34d5ec1c-e4cd-4481-a6f2-94e1589f4b0b"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberUnpaidRenewToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyFiberGenericEventToBilling_OK()
        {
            var parameters = new FiberGenericEventBillingNotification
            {
                ServiceId = 2212191,
                EventType = FiberServiceEventType.LineDeactivationRequestSent,
                EventDate = DateTime.Now
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberGenericEventToBilling(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyFiberGenericEventToOperator_OK()
        {
            var parameters = new FiberGenericEventOperatorNotification
            {
                ServiceId = 2212191,
                EventType = FiberServiceEventType.LineDeactivationRequestSent,
                EventDate = DateTime.Now
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberGenericEventToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyBuildingCoverage_OK()
        {
            // Instantiate workflow
            var operationInfo = new BuildingCoverageNotification
            {
                AnonymizedAfterMonths = 12
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyBuildingCoverageReminder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyFiberDeletePaymentDeviceToCustomer_OK()
        {
            var parameters = new FiberDeletePaymentDeviceCustomerNotification
            {
                FiberServiceIds = new List<int>() { 2211940 }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberDeletePaymentDeviceToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberMigrationEventToOperator_OK()
        {
            // Instantiate workflow
            var parameters = new FiberMigrationEventOperatorNotification
            {
                MigrationId = 123456,
                EventType = FiberServiceEventType.MigrationOutSessionCheckRequested,
                NotificationDate = DateTime.Now
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberMigrationEventToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberDocumentExpiredToOperator_OK()
        {
            var operationInfo = new FiberDocumentExpiredParameter()
            {
                ReminderCode = "CancelOrderWaitingForDoc"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberDocumentExpiredToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberStaticIpEventToCustomer_OK()
        {
            var operationInfo = new FiberStaticIpEventCustomerNotification()
            {
                ServiceId = 2213723,
                EventType = Aruba.Business.DTO.Enums.FiberServiceEventType.StaticIpv4Activated,
                IsOnDemandRequest = false
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberStaticIpEventToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
		}

        [TestMethod]
        public void Test_WFNotifyFiberAutoPayFailureToOperator_OK()
        {
            var parameters = new FiberAutoPayFailureOperatorNotification
            {
                ServiceId = 2212050,
                OrderId = 87113994,
                ExpirationDate = DateTime.Now
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberAutoPayFailureToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyFiberSddPaymentFailToOperator_OK()
        {
            var parameters = new FiberSddPaymentFailOperatorNotification
            {
                ServiceId = 2214435,
                OrderId = 87127372,
                SddPaymentId = 198
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberSddPaymentFailToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyStopGoToCustomer_StopGoActivation_OK()
        {
            var request = new FiberServiceStopGoParameters()
            {
                EventType = FiberServiceEventType.StopGoActivation,
                ServiceId = 2213997,
                EventId = Guid.NewGuid().ToString(),
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                SendEmail = false,
                SendSMS = true
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyStopGoToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyStopGoToCustomer_StopGoFinished_OK()
        {
            var request = new FiberServiceStopGoParameters()
            {
                EventType = FiberServiceEventType.StopGoFinished,
                ServiceId = 2213997,
                EventId = Guid.NewGuid().ToString(),
                SendEmail = false,
                SendSMS = true
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyStopGoToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyStopGoToCustomer_StopGoActivationEmail_OK()
        {
            var request = new FiberServiceStopGoParameters()
            {
                EventType = FiberServiceEventType.StopGoActivation,
                ServiceId = 2213997,
                EventId = Guid.NewGuid().ToString(),
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                SendEmail = true,
                SendSMS = false
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyStopGoToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyStopGoToCustomer_StopGoPeriodReactivated_OK()
        {
            var request = new FiberServiceStopGoParameters()
            {
                EventType = FiberServiceEventType.StopGoPeriodReactivated,
                SendEmail = true
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyStopGoToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberVoiceServiceEventToOperator_OK()
        {
            var parameters = new FiberVoiceServiceEventOperatorNotification
            {
                ServiceId = 2217410,
                //EventType = FiberServiceEventType.ActivationRequestSent,
                //EventType = FiberServiceEventType.ActivationAccepted,
                //EventType = FiberServiceEventType.DacConfirmed,
                //EventType = FiberServiceEventType.ActivationResumeRequestSent,
                //EventType = FiberServiceEventType.LineActivated,
                EventType = FiberServiceEventType.VoiceActivationFailed,
                //EventType = FiberServiceEventType.VoiceDeactivationRequested,
                EventDate = DateTime.Now
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFiberVoiceServiceEventToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyFWManualActivationRequestToOperator_OK()
        {
            var parameters = new FWManualActivationRequestOperatorNotification
            {
                WorkOrderId = 0,
                ProcessingSessionId = "34d5ec1c-e4cd-4481-a6f2-94e1589f4b0b"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyFWManualActivationRequestToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFNotifyNewOfferAvailabilityToCustomer_OK()
        {
            var parameters = new NewOfferAvailabilityCustomerNotification
            {
                ServiceId = 2212191
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyNewOfferAvailabilityToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberUnpaidOrderThreshold_OK()
        {
            var operationInfo = new FiberUnpaidOrderThresholdParameter();

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberUnpaidOrderThreshold(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberXboxGamePassVoucherEventToCustomer_OK()
        {
            var operationInfo = new FiberXboxGamePassVoucherEventCustomerNotification()
            {
                ServiceId = 123456,
                OrderId = 123456,
                VoucherId = 1,
                VoucherStatus = FiberXboxGamePassVoucherStatus.Generated
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(operationInfo, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberXboxGamePassVoucherEventToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberReferralEvent_OK()
        {
            var parameters = new FiberReferralEventNotification()
            {
                ReferredServiceId = 123456
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameters, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberReferralEvent(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFNotifyFiberYoloEventToCustomer_OK()
        {
            var parameters = new FiberYoloEventToCustomerNotification()
            {
                FiberServiceId = 123456,
                YoloServiceId = 123456,
                EventType = FiberServiceEventType.YoloServiceActivationScheduled
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameters, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFNotifyFiberYoloEventToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessFiberAppointmentSurvey_OK()
        {
            var parameters = new ProcessFiberAppointmentSurveyParameter();

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameters, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessFiberAppointmentSurvey(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}