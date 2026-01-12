using System;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessOFDeliveryRescheduleNotice : OperationBase<DTO.OFGenericRescheduleNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFGenericRescheduleNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessOFDeliveryRescheduleNotice(DTO.OFGenericRescheduleNotice parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private OpenFiberNoticeProcessingHelper processingHelper;
        private NoticeProcessingLock processingLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberServiceWorkOrder workOrder;
        private ReadModel.FiberServiceNoticeProcessingData serviceData;
        private DTO.Enums.FiberServiceEventType eventType = DTO.Enums.FiberServiceEventType.DacConfirmed;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            processingHelper = new OpenFiberNoticeProcessingHelper(deliveryReadModelInterface, deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            NoticeProcessingResult processingResult;
            try
            {
                workOrder = processingHelper.GetWorkOrder(Parameter.OrderCodeOLO);
                serviceId = workOrder.GetServiceId();
                processingLock = processingHelper.SetProcessingLock(NoticeProcessingLock.Create(workOrder));

                SetProcessingContext();
                EnsureRescheduleAllowed();

                processingResult = ProcessReschedule();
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

        private void EnsureRescheduleAllowed()
        {
            if (workOrder.Type != ReadModel.Enums.FiberServiceWorkOrderType.Activation)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_RESCHEDULENOTALLOWED.AddPar(workOrder.OrderCodeOLO, workOrder.Type.ToString()));
            }

            if (Parameter.IsMigrationNotice && !serviceData.ActivationType.IsMigration())
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_MIGRATIONNOTICENOTALLOWED.AddPar("WHS_RescheduleMig", workOrder.OrderCodeOLO));
            }

            if (!Parameter.IsMigrationNotice && serviceData.ActivationType.IsMigration())
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_ACTIVATIONNOTICENOTALLOWED.AddPar("OF_Reschedule", workOrder.OrderCodeOLO));
            }
        }

        private NoticeProcessingResult ProcessReschedule()
        {
            DateTime newDate = GetNewActivationAppointmentDate();

            DTO.Enums.FiberServiceActivationAppointmentStatus newStatus = Parameter.IsMigrationNotice
                ? DTO.Enums.FiberServiceActivationAppointmentStatus.MigrationConfirmed
                : DTO.Enums.FiberServiceActivationAppointmentStatus.DeliveryConfirmed;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, newDate, newStatus);

                processingHelper.StoreOperation(GetCurrentOperation(NoticeProcessingResult.Success));

                SendNotifications(newDate);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return NoticeProcessingResult.SuccessAndStored;
        }

        private DateTime GetNewActivationAppointmentDate()
        {
            TimeSpan time;
            if (Parameter.NewActivationAppointmentTime.HasValue)
            {
                time = Parameter.NewActivationAppointmentTime.Value.ToLocal().TimeOfDay;
            }
            else
            {
                time = serviceData.ActivationAppointmentDate.TimeOfDay;
            }

            return Parameter.NewActivationAppointmentDay.ToLocal().Date.Add(time);
        }

        private NoticeProcessingOperation GetCurrentOperation(NoticeProcessingResult processingResult) => new NoticeProcessingOperation
        {
            WorkOrderId = workOrder?.WorkOrderId,
            EventType = eventType,
            ProcessingRequest = ParentWorkflow.Message,
            NotificationPayload = Parameter.FullNotice,
            NotificationId = Parameter.NotificationId,
            NotificationDateUtc = Parameter.NotificationDate.ToUtc(),
            NotificationReasonCode = Parameter.RescheduleReasonCode,
            NotificationReasonMessage = Parameter.RescheduleReasonMessage,
            ProcessingDateUtc = processingDateUtc,
            ProcessingResult = processingResult
        };

        private void SendNotifications(DateTime newDate)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToCustomer", new DTO.FiberGenericEventCustomerNotification
            {
                EventType = DTO.Enums.FiberServiceEventType.DacConfirmed,
                EventId = Guid.NewGuid().ToString(),
                ServiceId = serviceId,
                OrderId = workOrder.OrderId,
                ActivationAppointmentDate = newDate
            });

            if (Parameter.IsMigrationNotice && serviceData.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToOperator", new DTO.FiberVoiceServiceEventOperatorNotification
                {
                    ServiceId = serviceId,
                    EventType = DTO.Enums.FiberServiceEventType.DacConfirmed,
                    EventDate = newDate
                });
            }
        }

        public override void Reverse()
        {
            processingLock?.Release();
        }
    }
}