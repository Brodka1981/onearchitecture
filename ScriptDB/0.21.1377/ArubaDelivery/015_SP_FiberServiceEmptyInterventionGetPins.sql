USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberServiceEmptyInterventionGetPins')
    DROP PROCEDURE [dbo].[FiberServiceEmptyInterventionGetPins]
GO

CREATE PROCEDURE [dbo].[FiberServiceEmptyInterventionGetPins]
    @CreationDateFrom DATETIME = NULL,
    @CreationDateTo DATETIME = NULL,
    @Pin VARCHAR(10) = NULL,
    @ServiceId INT = NULL,
    @OrderCodeOLO VARCHAR(50) = NULL,
    @FiberServiceEmptyInterventionStatusId INT = NULL,
    @FiberServiceEmptyInterventionId INT = NULL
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

    WHERE 1 = 1
        AND (@CreationDateFrom IS NULL OR CAST(ei.CreationDateUtc AS DATE) >=  CAST(@CreationDateFrom AS DATE))
        AND (@CreationDateTo IS NULL OR CAST(ei.CreationDateUtc AS DATE) <= CAST(@CreationDateTo AS DATE))
        AND (@Pin IS NULL OR ei.Pin = @Pin)
        AND (@ServiceId IS NULL OR wo.FiberServiceId = @ServiceId)
        AND (@OrderCodeOLO IS NULL OR wo.OrderCodeOLO = @OrderCodeOLO)
        AND (@FiberServiceEmptyInterventionStatusId IS NULL OR ei.FiberServiceEmptyInterventionStatusId = @FiberServiceEmptyInterventionStatusId)
        AND (@FiberServiceEmptyInterventionId IS NULL OR ei.FiberServiceEmptyInterventionId = @FiberServiceEmptyInterventionId)

    ORDER BY ei.FiberServiceEmptyInterventionId ASC

END
GO
