USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'FiberServiceEmptyInterventionGetPins')
    DROP PROCEDURE [dbo].[FiberServiceEmptyInterventionGetPins]
GO

CREATE PROCEDURE [dbo].[FiberServiceEmptyInterventionGetPins]
(
    @CreationDateFrom DATETIME = NULL,
    @CreationDateTo DATETIME = NULL,
    @Pin VARCHAR(10) = NULL,
    @ServiceId INT = NULL,
    @OrderCodeOLO VARCHAR(50) = NULL,
    @FiberServiceEmptyInterventionStatusId INT = NULL,
    @FiberServiceEmptyInterventionId INT = NULL,
    @OrderCustomerTypeId INT = NULL
)
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        EI.FiberServiceEmptyInterventionId,
        EI.Pin,
        WO.FiberServiceId,
        EI.FiberServiceWorkOrderId,
        WO.OrderCodeOLO,
        EI.CreationDateUtc,
        EI.CreatedBy,
        EI.FiberServiceEmptyInterventionStatusId,
        EI.OperatorReason,
        EI.OrderId,
        EI.OrderCreationDateUtc,
        EI.FiberServiceOperationId,
        O.RequestNotificationId,
        O.RequestReasonCode,
        O.RequestReasonMessage,
        O.FiberServiceEventTypeId
    FROM FiberServiceEmptyInterventions EI
    JOIN FiberServiceWorkOrders WO ON WO.FiberServiceWorkOrderId = EI.FiberServiceWorkOrderId
    LEFT JOIN FiberServices FS ON FS.ServiceId = WO.FiberServiceId
    LEFT JOIN FiberServiceOperations O ON O.FiberServiceOperationId = EI.FiberServiceOperationId
    WHERE 
        (@CreationDateFrom IS NULL OR CAST(EI.CreationDateUtc AS DATE) >= CAST(@CreationDateFrom AS DATE))
        AND (@CreationDateTo IS NULL OR CAST(EI.CreationDateUtc AS DATE) <= CAST(@CreationDateTo AS DATE))
        AND (@Pin IS NULL OR EI.Pin = @Pin)
        AND (@ServiceId IS NULL OR WO.FiberServiceId = @ServiceId)
        AND (@OrderCodeOLO IS NULL OR WO.OrderCodeOLO = @OrderCodeOLO)
        AND (@FiberServiceEmptyInterventionStatusId IS NULL OR EI.FiberServiceEmptyInterventionStatusId = @FiberServiceEmptyInterventionStatusId)
        AND (@FiberServiceEmptyInterventionId IS NULL OR EI.FiberServiceEmptyInterventionId = @FiberServiceEmptyInterventionId)
        AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
    ORDER BY EI.FiberServiceEmptyInterventionId ASC

END