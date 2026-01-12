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
    public class OPProcessOFIncomingMigrationWhsEventNotice : OperationBase<DTO.OFIncomingMigrationWhsEventNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFIncomingMigrationWhsEventNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessOFIncomingMigrationWhsEventNotice(DTO.OFIncomingMigrationWhsEventNotice parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private OpenFiberNoticeProcessingHelper processingHelper;
        private NoticeProcessingLock processingLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberServiceWorkOrder workOrder;
        private ReadModel.FiberServiceNoticeProcessingData serviceData;
        private DTO.Enums.FiberServiceEventType eventType = DTO.Enums.FiberServiceEventType.UnknownMigrationInWhsEvent;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            processingHelper = new OpenFiberNoticeProcessingHelper(deliveryReadModelInterface, deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            if (Parameter.EventType == DTO.OFIncomingMigrationWhsEventNoticeEventType.ContactInitiation)
            {
                eventType = DTO.Enums.FiberServiceEventType.MigrationInWhsContactInitiated;
            }

            NoticeProcessingResult processingResult;
            try
            {
                workOrder = processingHelper.GetWorkOrder(Parameter.OrderCodeRecipient);
                serviceId = workOrder.GetServiceId();
                processingLock = processingHelper.SetProcessingLock(NoticeProcessingLock.Create(workOrder));

                SetProcessingContext();
                EnsureWhsEventAllowed();

                processingResult = ProcessWhsEvent();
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
            workOrder = processingHelper.GetWorkOrder(Parameter.OrderCodeRecipient);
            serviceData = deliveryReadModelInterface.GetFiberServiceNoticeProcessingData(serviceId);
        }

        private void EnsureWhsEventAllowed()
        {
            if (workOrder.Type != ReadModel.Enums.FiberServiceWorkOrderType.Activation)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_INCOMINGMIGRATIONWHSEVENTNOTALLOWED.AddPar(workOrder.OrderCodeOLO, workOrder.Type.ToString()));
            }

            if (!serviceData.ActivationType.IsMigration())
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_MIGRATIONNOTICENOTALLOWED.AddPar("WHS_Event", workOrder.OrderCodeOLO));
            }
        }

        private NoticeProcessingResult ProcessWhsEvent()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                processingHelper.StoreOperation(GetCurrentOperation(NoticeProcessingResult.Success));

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return NoticeProcessingResult.SuccessAndStored;
        }

        private NoticeProcessingOperation GetCurrentOperation(NoticeProcessingResult processingResult) => new NoticeProcessingOperation
        {
            WorkOrderId = workOrder?.WorkOrderId,
            EventType = eventType,
            ProcessingRequest = ParentWorkflow.Message,
            NotificationPayload = Parameter,
            NotificationId = Parameter.NotificationId,
            NotificationDateUtc = Parameter.NotificationDate.ToUtc(),
            NotificationReasonCode = null,
            NotificationReasonMessage = null,
            ProcessingDateUtc = processingDateUtc,
            ProcessingResult = processingResult
        };

        public override void Reverse()
        {
            processingLock?.Release();
        }
    }
}