USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceOperations')
    DROP PROCEDURE [dbo].[GetFiberServiceOperations]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceOperations]
(
    @ServiceId INT = NULL,
    @WorkOrderId INT = NULL,
    @EventTypeId INT = NULL,
    @OrderCodeOLO VARCHAR(18) = NULL,
	@SortBy VARCHAR(50) = NULL,
	@SortMode VARCHAR(4) = NULL,
	@CurrentPage INT = NULL,
	@PageSize INT = NULL,
	@TotalRecord INT = NULL OUTPUT
)
AS
BEGIN
	
    IF 1 = 2
    BEGIN
		SELECT
            CAST(NULL AS INT) AS ServiceId,
            CAST(NULL AS INT) AS FiberServiceEventTypeId,
            CAST(NULL AS INT) AS FiberServiceOperationId,
            CAST(NULL AS INT) AS FiberServiceWorkOrderId,
            CAST(NULL AS INT) AS FiberServiceWorkOrderTypeId,
            CAST(NULL AS DATETIME) AS RequestDateUtc,
            CAST(NULL AS DATETIME) AS RequestNotificationDateUtc,
            CAST(NULL AS NVARCHAR(100)) RequestNotificationId,
            CAST(NULL AS BIT) RequestSuccess,
            CAST(NULL AS VARCHAR(50)) RequestReasonCode,
            CAST(NULL AS NVARCHAR(255)) RequestReasonMessage,
            CAST(NULL AS BIT) ResponseSuccess,
            CAST(NULL AS VARCHAR(50)) ResponseReasonCode,
            CAST(NULL AS NVARCHAR(255)) ResponseReasonMessage,
            CAST(NULL AS BIT) ProcessingSuccess,
            CAST(NULL AS BIT) ProcessingManualExecution,
            CAST(NULL AS INT) ProcessingAttempt,
            CAST(NULL AS VARCHAR(50)) ProcessingSessionId,
            CAST(NULL AS INT) ProcessingMessageId,
            CAST(NULL AS VARCHAR(150)) OperationName,
            CAST(NULL AS VARCHAR(3)) OperationSource,
			CAST(NULL AS BIT) IsExternalOperationSource,
            CAST(NULL AS VARCHAR(18)) OrderCodeOLO
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM 
        (SELECT
            FSWO.FiberServiceId
        FROM FiberServiceWorkOrders FSWO
        JOIN FiberServiceOperations FSO ON FSO.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId
        JOIN FiberServiceEventTypes FSETypes ON FSETypes.FiberServiceEventTypeId = FSO.FiberServiceEventTypeId
        WHERE
            (@ServiceId IS NULL OR FSWO.FiberServiceId = @ServiceId)
            AND (@WorkOrderId IS NULL OR FSWO.FiberServiceWorkOrderId = @WorkOrderId)
            AND (@EventTypeId IS NULL OR FSO.FiberServiceEventTypeId = @EventTypeId)
            AND (@OrderCodeOLO IS NULL OR FSWO.OrderCodeOLO = @OrderCodeOLO)
        ) AS T

    SELECT 
        T.FiberServiceId AS ServiceId,
        T.FiberServiceEventTypeId,
        T.FiberServiceOperationId,
        T.FiberServiceWorkOrderId,
        T.FiberServiceWorkOrderTypeId,
        T.RequestDateUtc,
        T.RequestNotificationDateUtc,
        T.RequestNotificationId,
        T.RequestSuccess,
        T.RequestReasonCode,
        T.RequestReasonMessage,
        T.ResponseSuccess,
        T.ResponseReasonCode,
        T.ResponseReasonMessage,
        T.ProcessingSuccess,
        T.ProcessingManualExecution,
        T.ProcessingAttempt,
		T.ProcessingSessionId,
		T.ProcessingMessageId,
        T.Operation AS OperationName,
        T.[Source] AS OperationSource,
		T.IsExternalSource AS IsExternalOperationSource,
        T.OrderCodeOLO
    FROM
        (SELECT 
            FSWO.FiberServiceId,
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
            FSETypes.Operation,
            FSETypes.[Source],
			FSETypes.IsExternalSource,
            FSWO.OrderCodeOLO,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN FSO.FiberServiceOperationId END ASC,
                    CASE WHEN @SortBy = 'FiberServiceOperationId' AND @SortMode ='ASC' THEN FSO.FiberServiceOperationId END ASC,
                    CASE WHEN @SortBy = 'FiberServiceOperationId' AND @SortMode = 'DESC' THEN FSO.FiberServiceOperationId END DESC,
                    CASE WHEN @SortBy = 'RequestDateUtc' AND @SortMode = 'ASC' THEN FSO.RequestDateUtc END ASC,
                    CASE WHEN @SortBy = 'RequestDateUtc' AND @SortMode = 'DESC' THEN FSO.RequestDateUtc END DESC,
                    CASE WHEN @SortBy = 'RequestNotificationDateUtc' AND @SortMode = 'ASC' THEN FSO.RequestNotificationDateUtc END ASC,
                    CASE WHEN @SortBy = 'RequestNotificationDateUtc' AND @SortMode = 'DESC' THEN FSO.RequestNotificationDateUtc END DESC
            ) AS RowNum
        FROM FiberServiceWorkOrders FSWO
        JOIN FiberServiceOperations FSO ON FSO.FiberServiceWorkOrderId = FSWO.FiberServiceWorkOrderId
        JOIN FiberServiceEventTypes FSETypes ON FSETypes.FiberServiceEventTypeId = FSO.FiberServiceEventTypeId
        WHERE
            (@ServiceId IS NULL OR FSWO.FiberServiceId = @ServiceId)
            AND (@WorkOrderId IS NULL OR FSWO.FiberServiceWorkOrderId = @WorkOrderId)
            AND (@EventTypeId IS NULL OR FSO.FiberServiceEventTypeId = @EventTypeId)
            AND (@OrderCodeOLO IS NULL OR FSWO.OrderCodeOLO = @OrderCodeOLO)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END