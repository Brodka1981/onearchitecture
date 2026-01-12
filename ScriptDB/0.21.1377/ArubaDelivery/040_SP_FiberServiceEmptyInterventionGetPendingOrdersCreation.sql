USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberServiceEmptyInterventionGetPendingOrdersCreation')
    DROP PROCEDURE [dbo].[FiberServiceEmptyInterventionGetPendingOrdersCreation]
GO

CREATE PROCEDURE [dbo].[FiberServiceEmptyInterventionGetPendingOrdersCreation]
AS
BEGIN
	SET NOCOUNT ON;

    SELECT
        ei.FiberServiceEmptyInterventionId, ei.Pin, wo.FiberServiceId, ei.FiberServiceWorkOrderId,
        wo.OrderCodeOLO, ei.CreationDateUtc, ei.CreatedBy, ei.FiberServiceEmptyInterventionStatusId,
        ei.OperatorReason, ei.OrderId, ei.OrderCreationDateUtc,
        ei.FiberServiceOperationId, op.RequestNotificationId, op.RequestReasonCode,
        op.RequestReasonMessage, op.FiberServiceEventTypeId

    FROM FiberServiceEmptyInterventions ei
    JOIN FiberServiceWorkOrders wo ON wo.FiberServiceWorkOrderId = ei.FiberServiceWorkOrderId
    LEFT JOIN FiberServiceOperations op ON op.FiberServiceOperationId = ei.FiberServiceOperationId
    JOIN Services s ON s.ServiceId = wo.FiberServiceId

    WHERE 1 = 1
        AND ei.OrderId IS NULL
        AND ei.OrderCreationDateUtc IS NULL
        AND s.ActivatedOnUtc <= (GETUTCDATE() - 30)
        AND ei.FiberServiceEmptyInterventionStatusId = 4 -- Valid

    ORDER BY ei.FiberServiceEmptyInterventionId ASC

END
GO
