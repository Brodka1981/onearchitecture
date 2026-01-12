USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceOperation')
    DROP PROCEDURE [dbo].[GetFiberServiceOperation]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceOperation]
(
    @OperationId INT
)
AS
BEGIN

    SELECT 
        FS.ServiceId,
        FSO.FiberServiceEventTypeId,
        FSO.FiberServiceOperationId,
        FSO.FiberServiceWorkOrderId,
        FSWO.FiberServiceWorkOrderTypeId,
        FSO.RequestDateUtc,
        FSO.RequestNotificationDateUtc,
        FSO.RequestNotificationId,
        FSO.RequestSuccess,
        FSO.RequestReasonCode,
        FSO.RequestReasonMessage,
        FSO.ResponseSuccess,
        FSO.ResponseReasonCode,
        FSO.ResponseReasonMessage,
        FSO.ProcessingSuccess,
        FSO.ProcessingManualExecution,
        FSO.ProcessingAttempt,
        FSO.ProcessingSessionId,
        FSO.ProcessingMessageId,
        FSETypes.Operation AS OperationName,
        FSETypes.[Source] AS OperationSource,
        FSWO.OrderCodeOLO
    FROM FiberServices FS
    JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
    JOIN FiberServiceOperations FSO ON FSO.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId
    JOIN FiberServiceEventTypes FSETypes ON FSETypes.FiberServiceEventTypeId = FSO.FiberServiceEventTypeId
    WHERE FiberServiceOperationId = @OperationId

END