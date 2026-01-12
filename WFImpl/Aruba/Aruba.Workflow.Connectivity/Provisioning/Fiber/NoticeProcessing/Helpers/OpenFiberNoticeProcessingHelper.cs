using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers
{
    class OpenFiberNoticeProcessingHelper : NoticeProcessingHelper<ReadModel.OFNoticeProcessingResult>
    {
        public OpenFiberNoticeProcessingHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
            : base(deliveryReadModelInterface, deliveryModelInterface)
        {
        }

        protected override NoticeProcessingResult CreateFailedProcessingResult(MessageCode messageCode, Exception processingException)
        {
            return new NoticeProcessingResult(
                messageCode: messageCode,
                resultReasonMessage: MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_GENERALPROCESSINGERROR.Message,
                resultReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.GeneralProcessingError,
                processingException: processingException
            );
        }

        protected override ReadModel.OFNoticeProcessingResult CreateOperationResult(NoticeProcessingResult processingResult, string notificationId) => new ReadModel.OFNoticeProcessingResult
        {
            NotificationId = notificationId,
            Result = processingResult.IsSuccess ? ReadModel.OFNoticeProcessingResultCode.Success : ReadModel.OFNoticeProcessingResultCode.Failure,
            ResultReasonCode = processingResult.ResultReasonCode,
            ResultReasonMessage = processingResult.ResultReasonMessage
        };

        private static readonly ReadModel.Enums.FiberServiceWorkOrderType[] RetrievedWorkOrderTypes = {
            ReadModel.Enums.FiberServiceWorkOrderType.Activation,
            ReadModel.Enums.FiberServiceWorkOrderType.Modification,
            ReadModel.Enums.FiberServiceWorkOrderType.Deactivation,
            ReadModel.Enums.FiberServiceWorkOrderType.MigrationKit
        };

        public ReadModel.FiberServiceWorkOrder GetWorkOrder(string orderCodeOLO)
        {
            ReadModel.FiberServiceWorkOrder workOrder = null;

            List<ReadModel.FiberServiceWorkOrder> workOrders = deliveryReadModelInterface.GetFiberServiceWorkOrders(null, null, orderCodeOLO, null)
                .Where(wo => RetrievedWorkOrderTypes.Contains(wo.Type))
                .ToList();

            if (!workOrders.Any())
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERNOTEXIST.AddPar(orderCodeOLO),
                    ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError
                );
            }

            IEnumerable<ReadModel.FiberServiceWorkOrder> activeWorkOrders = workOrders.Where(wo => !wo.IsClosed);

            if (!activeWorkOrders.Any())
            {
                workOrder = workOrders
                    .OrderByDescending(wo => wo.EndDateUtc.Value)
                    .First();
            }
            else
            {
                if (activeWorkOrders.Count() > 1)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERAMBIGOUS.AddPar(orderCodeOLO));
                }

                workOrder = activeWorkOrders.Single();
            }

            return workOrder;
        }

        public NoticeProcessingLock SetProcessingLock(NoticeProcessingLock processingLock)
        {
            bool? isLockAcquired = processingLock.Set(deliveryModelInterface);

            if (isLockAcquired == false)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_PROCESSINGINPROGRESS.AddPar(processingLock.LockTargetIdentity),
                    ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.GeneralProcessingError
                );
            }

            return isLockAcquired == true ? processingLock : null;
        }
    }

    class OpenFiberNoticeProcessingException : NoticeProcessingException
    {
        public OpenFiberNoticeProcessingException(MessageCode messageCode, string ofReasonMessage = null, string ofReasonCode = null)
            : base(messageCode, ofReasonMessage ?? messageCode.Message, ofReasonCode ?? ReadModel.OFNoticeProcessingResultReasonCode.NoticeProcessingError)
        {
        }
    }
}