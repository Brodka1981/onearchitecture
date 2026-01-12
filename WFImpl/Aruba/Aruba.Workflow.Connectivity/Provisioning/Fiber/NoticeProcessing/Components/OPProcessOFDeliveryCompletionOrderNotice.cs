using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers;
using System;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessOFDeliveryCompletionOrderNotice : OperationBase<DTO.OFGenericCompletionOrderNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFGenericCompletionOrderNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessOFDeliveryCompletionOrderNotice(DTO.OFGenericCompletionOrderNotice parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private OpenFiberNoticeProcessingHelper processingHelper;
        private NoticeProcessingLock processingLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberServiceWorkOrder workOrder;
        private ReadModel.FiberServiceNoticeProcessingData serviceData;
        private DTO.Enums.FiberServiceEventType eventType = DTO.Enums.FiberServiceEventType.UnknownCompletionOrderEvent;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            processingHelper = new OpenFiberNoticeProcessingHelper(deliveryReadModelInterface, deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            eventType = IsSuccessfulCompletion
                ? DTO.Enums.FiberServiceEventType.LineActivated
                : DTO.Enums.FiberServiceEventType.LineActivationFailed;

            NoticeProcessingResult processingResult;
            try
            {
                workOrder = processingHelper.GetWorkOrder(Parameter.OrderCodeOLO);
                serviceId = workOrder.GetServiceId();
                processingLock = processingHelper.SetProcessingLock(NoticeProcessingLock.Create(workOrder));

                SetProcessingContext();
                EnsureCompletionAllowed();

                if (IsSuccessfulCompletion)
                {
                    processingResult = ProcessSuccessfulCompletion();
                }
                else
                {
                    processingResult = ProcessFailedCompletion();
                }
            }
            catch (Exception ex)
            {
                processingResult = processingHelper.GetErrorResult(ex);
            }

            Result = processingHelper.StoreAndGetResult(GetCurrentOperation(processingResult));

            processingLock?.Release();

            processingResult.EnsureSuccess();
        }

        private void SetProcessingContext()
        {
            workOrder = processingHelper.GetWorkOrder(Parameter.OrderCodeOLO);
            serviceData = deliveryReadModelInterface.GetFiberServiceNoticeProcessingData(serviceId);
        }

        private void EnsureCompletionAllowed()
        {
            if (workOrder.Type != ReadModel.Enums.FiberServiceWorkOrderType.Activation)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_COMPLETIONORDERNOTALLOWED.AddPar(workOrder.OrderCodeOLO, workOrder.Type.ToString()));
            }

            if (Parameter.IsMigrationNotice && !serviceData.ActivationType.IsMigration())
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_MIGRATIONNOTICENOTALLOWED.AddPar("WHS_CompletionOrderMig", workOrder.OrderCodeOLO));
            }

            if (!Parameter.IsMigrationNotice && serviceData.ActivationType.IsMigration())
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_ACTIVATIONNOTICENOTALLOWED.AddPar("OF_CompletionOrder_OpenStream", workOrder.OrderCodeOLO));
            }

            if (workOrder.IsClosed)
            {
                bool isFinalNotificationRetry = IsSuccessfulCompletion && workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleted
                    || !IsSuccessfulCompletion && workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleteFailed;

                if (!isFinalNotificationRetry)
                {
                    throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERNOTACTIVE.AddPar(workOrder.OrderCodeOLO, $" ({workOrder.Status})"),
                        ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERNOTACTIVE.AddPar(workOrder.OrderCodeOLO, string.Empty).Message
                    );
                }
            }
        }

        private NoticeProcessingResult ProcessSuccessfulCompletion()
        {
            if (workOrder.IsClosed) return NoticeProcessingResult.Success; // return success to OF, but don't process notification since we are already in this state

            EnsureOFResourceIdUniqueness();

            if (ContainsFWe2eId)
            {
                EnsureFWe2eIdUniqueness();
            }

            DateTime completionDate = GetCompletionDate();

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
            ReadModel.FiberServiceVoice voiceService = deliveryReadModelInterface.GetFiberServiceVoice(serviceData.ServiceId);
            
            DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery customInstallationDeliveryResult = GetOFAdditionalServiceDeliveryResult(OpenFiberProvisioningConstants.CustomInstallationOFServiceName);

            DTO.OFGenericCompletionOrderNoticeDeviceDelivery routerDeliveryResult = null;
            if (!string.IsNullOrWhiteSpace(service.RouterOFDeviceType))
            {
                routerDeliveryResult = GetOFDeviceDeliveryResult(service.RouterOFDeviceType);
            }

            DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery supportDeliveryResult = null;
            if (!string.IsNullOrWhiteSpace(service.SupportOFServiceName))
            {
                supportDeliveryResult = GetOFAdditionalServiceDeliveryResult(service.SupportOFServiceName);
            }

            TimeSpan postDeliveryCheckDelay = GetPostDeliveryCheckDelay(service, routerDeliveryResult);
            DateTime postDeliveryCheckOnUtc = DateTime.UtcNow.Add(postDeliveryCheckDelay);

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceOFResourceId(serviceId, Parameter.ResourceId);
                deliveryModelInterface.SetFiberServiceCosCode(serviceId, Parameter.CosCode);
                if (ContainsFWe2eId)
                {
                    deliveryModelInterface.SetFiberServiceFWe2eId(serviceId, Parameter.FWe2eId);
                }

                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.ActivationCompleted, processingDateUtc, processingDateUtc, completionDate);

                // service status is set to "activating" only for case when OF notification "fixes" our status (there was a status mismatch between us and OF)
                // service status is set to "active" during finalization processing (separate scheduler)
                deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId, DTO.Enums.ConnectivityServiceStatus.Activating);
                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.Activating, processingDateUtc);

                int? customInstallationDeliveryResultId = service.CustomInstallationDeliveryResultId;
                if (customInstallationDeliveryResult != null)
                {
                    customInstallationDeliveryResultId = SaveAdditionalDeliveryResult(customInstallationDeliveryResultId, customInstallationDeliveryResult);
                }

                int? routerDeliveryResultId = service.RouterDeliveryResultId;
                if (routerDeliveryResult != null)
                {
                    deliveryModelInterface.SetFiberServiceOFRouterId(serviceId, routerDeliveryResult.DeviceId);
                    routerDeliveryResultId = SaveAdditionalDeliveryResult(routerDeliveryResultId, routerDeliveryResult);
                }

                int? supportDeliveryResultId = service.SupportDeliveryResultId;
                if (supportDeliveryResult != null)
                {
                    supportDeliveryResultId = SaveAdditionalDeliveryResult(supportDeliveryResultId, supportDeliveryResult);
                }

                deliveryModelInterface.SetFiberServiceAdditionalDeliveryResults(serviceId, routerDeliveryResultId, supportDeliveryResultId, customInstallationDeliveryResultId);

                deliveryModelInterface.SetFiberServicePostDeliveryCheck(serviceId, false, postDeliveryCheckOnUtc);

                deliveryModelInterface.CreateFiberServiceMetric(serviceId);

                processingHelper.StoreOperation(GetCurrentOperation(NoticeProcessingResult.Success));

                NotifyDeliverySuccess(service, voiceService);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return NoticeProcessingResult.SuccessAndStored;
        }

        private NoticeProcessingResult ProcessFailedCompletion()
        {
            if (workOrder.IsClosed) return NoticeProcessingResult.Success; // return success to OF, but don't process notification since we are already in this state

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.ActivationCompleteFailed, processingDateUtc, processingDateUtc);

                deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId, DTO.Enums.ConnectivityServiceStatus.ActivationFailed);
                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.ActivatingError, processingDateUtc);

                // reset activation state
                deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, serviceData.ActivationAppointmentDate, ActivationAppointmentDateUtility.GetInitialStatus(Parameter.IsMigrationNotice));
                deliveryModelInterface.SetFiberServiceOFServiceId(serviceId, null);

                processingHelper.StoreOperation(GetCurrentOperation(NoticeProcessingResult.Success));

                NotifyDeliveryFailure();

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return NoticeProcessingResult.SuccessAndStored;
        }

        private bool ContainsFWe2eId => !string.IsNullOrWhiteSpace(Parameter.FWe2eId);

        private void EnsureOFResourceIdUniqueness()
        {
            if (deliveryReadModelInterface.GetFiberServiceIds(ofResourceId: Parameter.ResourceId, cosCode: Parameter.CosCode, includeDismissedExternalIds: false).Any(srv => srv.ServiceId != serviceId))
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTUNIQUE.AddPar("OFResourceId (ID_RISORSA)"),
                    ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError,
                    ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTUNIQUE.AddPar("ID_RISORSA").Message
                );
            }
        }

        private void EnsureFWe2eIdUniqueness()
        {
            if (deliveryReadModelInterface.GetFiberServiceIds(fwe2eId: Parameter.FWe2eId, includeDismissedExternalIds: false).Any(srv => srv.ServiceId != serviceId))
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTUNIQUE.AddPar("FWe2eId (ID E2E)"),
                    ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError,
                    ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTUNIQUE.AddPar("ID E2E").Message
                );
            }
        }

        private DateTime GetCompletionDate()
        {
            DateTime completionDate = Parameter.CompletionDay.ToLocal().Date;

            if (Parameter.CompletionTime.HasValue)
            {
                completionDate = completionDate.Add(Parameter.CompletionTime.Value.ToLocal().TimeOfDay);
            }

            return completionDate;
        }

        private DTO.OFGenericCompletionOrderNoticeDeviceDelivery GetOFDeviceDeliveryResult(string ofDeviceType)
        {
            DTO.OFGenericCompletionOrderNoticeDeviceDelivery deliveryResult = Parameter.DeviceDeliveries?.FirstOrDefault(result => string.Equals(result.DeviceType, ofDeviceType, StringComparison.InvariantCultureIgnoreCase));

            if (deliveryResult != null && deliveryResult.DeliveryStatus == DTO.Enums.FiberServiceAdditionalDeliveryStatus.Unknown)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("DeliveryResult (ESITO_CONSEGNA_APPARATO)"),
                    ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError,
                    ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("ESITO_CONSEGNA_APPARATO").Message
                );
            }

            return deliveryResult;
        }

        private DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery GetOFAdditionalServiceDeliveryResult(string ofServiceName)
        {
            DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery deliveryResult = Parameter.AdditionalServiceDeliveries?.FirstOrDefault(result => string.Equals(result.ServiceName, ofServiceName, StringComparison.InvariantCultureIgnoreCase));

            if (deliveryResult != null && deliveryResult.DeliveryStatus == DTO.Enums.FiberServiceAdditionalDeliveryStatus.Unknown)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("DeliveryResult (ESITO_SERVIZIO)"),
                    ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError,
                    ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("ESITO_SERVIZIO").Message
                );
            }

            return deliveryResult;
        }

        private int SaveAdditionalDeliveryResult(int? resultId, DTO.OFGenericCompletionOrderNoticeDeviceDelivery ofDeliveryResult) => SaveAdditionalDeliveryResult(resultId, new DTO.FiberServiceAdditionalDeliveryResult
        {
            Status = ofDeliveryResult.DeliveryStatus,
            ReasonCode = ofDeliveryResult.ResultReasonCode,
            ReasonMessage = ofDeliveryResult.ResultReasonMessage
        });

        private int SaveAdditionalDeliveryResult(int? resultId, DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery ofDeliveryResult) => SaveAdditionalDeliveryResult(resultId, new DTO.FiberServiceAdditionalDeliveryResult
        {
            Status = ofDeliveryResult.DeliveryStatus,
            ReasonCode = ofDeliveryResult.ResultReasonCode,
            ReasonMessage = ofDeliveryResult.ResultReasonMessage
        });

        private int SaveAdditionalDeliveryResult(int? resultId, DTO.FiberServiceAdditionalDeliveryResult result)
        {
            int newResultId;

            if (resultId.HasValue)
            {
                deliveryModelInterface.UpdateFiberServiceAdditionalDeliveryResult(resultId.Value, result);
                newResultId = resultId.Value;
            }
            else
            {
                newResultId = deliveryModelInterface.CreateFiberServiceAdditionalDeliveryResult(result);
            }

            return newResultId;
        }

        private TimeSpan GetPostDeliveryCheckDelay(ReadModel.FiberService service, DTO.OFGenericCompletionOrderNoticeDeviceDelivery routerDeliveryResult)
        {
            TimeSpan delay;

            if (routerDeliveryResult?.DeliveryStatus == DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDeliveredInstalled)
            {
                if (!TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.PostDeliveryCheck.ProviderRouterDelay"), CultureInfo.InvariantCulture, out delay))
                {
                    delay = TimeSpan.FromMinutes(15);
                }
            }
            else if (service.RouterTypeCode != null && service.RouterOFDeviceType == null)
            {
                if (!TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.PostDeliveryCheck.ArubaRouterDelay"), CultureInfo.InvariantCulture, out delay))
                {
                    delay = TimeSpan.FromHours(72);
                }
            }
            else
            {
                if (!TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.PostDeliveryCheck.CustomerRouterDelay"), CultureInfo.InvariantCulture, out delay))
                {
                    delay = TimeSpan.FromHours(24);
                }
            }

            return delay;
        }

        private bool IsSuccessfulCompletion => Parameter.CompletionResult;

        private NoticeProcessingOperation GetCurrentOperation(NoticeProcessingResult processingResult) => new NoticeProcessingOperation
        {
            WorkOrderId = workOrder?.WorkOrderId,
            EventType = eventType,
            ProcessingRequest = ParentWorkflow.Message,
            NotificationPayload = Parameter.FullNotice,
            NotificationId = Parameter.NotificationId,
            NotificationDateUtc = Parameter.NotificationDate.ToUtc(),
            NotificationReasonCode = Parameter.ResultReasonCode,
            NotificationReasonMessage = Parameter.ResultReasonMessage,
            ProcessingDateUtc = processingDateUtc,
            ProcessingResult = processingResult
        };

        private void NotifyDeliverySuccess(ReadModel.FiberService fiberService, ReadModel.FiberServiceVoice voiceService)
        {
            if (serviceData.VoiceServiceActivationType.HasValue)
            {
                // Temp fix to handle ongoing legacy activation, to be removed
                if (voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation)
                {
                    ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToOperator", new DTO.FiberVoiceServiceEventOperatorNotification
                    {
                        ServiceId = serviceId,
                        EventType = DTO.Enums.FiberServiceEventType.LineActivated,
                        EventDate = processingDateUtc.ToLocalTime()
                    });
                }
            }
            
            if (fiberService.IsMise || fiberService.FiberServiceOrderCustomerTypeId == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToOperator", new DTO.FiberGenericEventOperatorNotification
                {
                    ServiceId = serviceId,
                    EventType = DTO.Enums.FiberServiceEventType.LineActivated,
                    EventDate = processingDateUtc.ToLocalTime()
                });
            }
        }

        private void NotifyDeliveryFailure()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyOFDeliveryProblemToOperator", new DTO.OFDeliveryProblemOperatorNotification
            {
                ServiceId = serviceId,
                EventType = DTO.Enums.FiberServiceEventType.LineActivationFailed,
                IsMigrationEvent = Parameter.IsMigrationNotice,
                Note = Parameter.Note,
                NotificationDate = Parameter.NotificationDate.ToLocal(),
                OrderCodeOLO = Parameter.OrderCodeOLO,
                PinCode = null,
                ReasonCode = Parameter.ResultReasonCode,
                ReasonMessage = Parameter.ResultReasonMessage
            });

            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToCustomer", new DTO.FiberGenericEventCustomerNotification
            {
                EventType = DTO.Enums.FiberServiceEventType.LineActivationFailed,
                EventId = $"WorkOrder_{workOrder.OrderCodeOLO}",
                ServiceId = serviceId,
                OrderId = workOrder.OrderId
            });
        }

        public override void Reverse()
        {
            processingLock?.Release();
        }
    }
}