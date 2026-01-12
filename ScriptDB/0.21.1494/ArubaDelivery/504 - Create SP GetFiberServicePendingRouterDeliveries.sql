USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingRouterDeliveries')
    DROP PROCEDURE [dbo].[GetFiberServicePendingRouterDeliveries]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingRouterDeliveries]
AS
BEGIN

    DECLARE @deliverySdoNotifyEventTypeId INT = (SELECT FiberServiceEventTypeId FROM FiberServiceEventTypes WHERE [Name] = 'RouterDeliverySdoNotify')
    DECLARE @returnSdoNotifyEventTypeId INT = (SELECT FiberServiceEventTypeId FROM FiberServiceEventTypes WHERE [Name] = 'RouterReturnSdoNotify')

    SELECT
        FS.ServiceId,
        FSWO.FiberServiceWorkOrderId AS WorkOrderId,
		FSWO.OrderCodeOLO AS WorkOrderCode,
        FSWO.FiberServiceWorkOrderTypeId AS WorkOrderTypeId,
        FSWO.FiberServiceWorkOrderStatusId AS WorkOrderStatusId,
        FSO_DeliverySdoNotify.FiberServiceOperationId AS DeliverySdoNotifyOperationId,
        FSO_DeliverySdoNotify.ProcessingAttempt AS DeliverySdoNotifyProcessingAttempt,
		FSO_DeliverySdoNotify.RequestNotificationId AS DeliverySdoNotifyIssueKey,
        FSO_ReturnSdoNotify.FiberServiceOperationId AS ReturnSdoNotifyOperationId,
        FSO_ReturnSdoNotify.ProcessingAttempt AS ReturnSdoNotifyProcessingAttempt,
		FSO_ReturnSdoNotify.RequestNotificationId AS ReturnSdoNotifyIssueKey
    FROM FiberServiceWorkOrders FSWO
    JOIN FiberServiceWorkOrderTypes FSWOT ON FSWOT.FiberServiceWorkOrderTypeId = FSWO.FiberServiceWorkOrderTypeId
    JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
    JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
	JOIN ConnectivityServiceStatuses CSS ON CSS.ConnectivityServiceStatusId = FS.ConnectivityServiceStatusId
    LEFT JOIN FiberServiceOperations FSO_DeliverySdoNotify ON FSO_DeliverySdoNotify.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId AND FSO_DeliverySdoNotify.FiberServiceEventTypeId = @deliverySdoNotifyEventTypeId
    LEFT JOIN FiberServiceOperations FSO_ReturnSdoNotify ON FSO_ReturnSdoNotify.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId AND FSO_ReturnSdoNotify.FiberServiceEventTypeId = @returnSdoNotifyEventTypeId
    WHERE CSS.[Name] <> 'ActivationCancelled' AND FSWOS.[Name] = 'RouterDeliveryAllowed' AND (FSO_DeliverySdoNotify.ProcessingSuccess IS NULL OR FSO_DeliverySdoNotify.ProcessingSuccess = 0)
        OR FSWOS.[Name] = 'RouterReturnPending' AND (FSO_ReturnSdoNotify.ProcessingSuccess IS NULL OR FSO_ReturnSdoNotify.ProcessingSuccess = 0)
        OR CSS.[Name] = 'ActivationCancelled' AND FSWOS.[Name] IN ('RouterDeliveryRequestSent', 'RouterDeliveryCompleted') AND (FSO_ReturnSdoNotify.ProcessingSuccess IS NULL OR FSO_ReturnSdoNotify.ProcessingSuccess = 0)

END
