USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceWorkOrders')
	DROP PROCEDURE [dbo].[GetFiberServiceWorkOrders]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceWorkOrders]
(
	@ServiceId INT = NULL,
	@WorkOrderTypeId INT = NULL,
	@OrderCodeOLO VARCHAR(18) = NULL,
	@OrderId INT = NULL,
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
			CAST(NULL AS INT) AS FiberServiceWorkOrderId,
			CAST(NULL AS INT) AS FiberServiceWorkOrderTypeId,
			CAST(NULL AS INT) AS FiberServiceId,
			CAST(NULL AS INT) AS FiberServiceWorkOrderStatusId,
			CAST(NULL AS INT) AS OrderId,
			CAST(NULL AS VARCHAR(18)) OrderCodeOLO,
			CAST(NULL AS DATETIME) AS StartDateUtc,
			CAST(NULL AS DATETIME) AS UpdateDateUtc,
			CAST(NULL AS DATETIME) AS EndDateUtc,
			CAST(NULL AS DATETIME) AS CompletionDateUtc,
			CAST(NULL AS BIT) AS IsRadiusProcessed,
			CAST(NULL AS BIT) AS IsAcsProcessed,
			CAST(NULL AS BIT) AS IsFinalized,
			CAST(NULL AS VARCHAR(50)) OFServiceId,
			CAST(NULL AS BIT) AS IsServiceOrderProcessingCompleted
    END

	SELECT
		@TotalRecord = COUNT(1)
	FROM 
		(SELECT
			FiberServiceWorkOrderId
		FROM FiberServiceWorkOrders
		WHERE
			(@ServiceId IS NULL OR FiberServiceId = @ServiceId)
			AND (@WorkOrderTypeId IS NULL OR FiberServiceWorkOrderTypeId = @WorkOrderTypeId)
			AND (@OrderCodeOLO IS NULL OR OrderCodeOLO = @OrderCodeOLO)
			AND (@OrderId IS NULL OR OrderId = @OrderId)
		) AS T

	SELECT
		T.FiberServiceWorkOrderId,
		T.FiberServiceWorkOrderTypeId,
		T.FiberServiceId,
		T.FiberServiceWorkOrderStatusId,
		T.OrderId,
		T.OrderCodeOLO,
		T.StartDateUtc,
		T.UpdateDateUtc,
		T.EndDateUtc,
		T.CompletionDateUtc,
        T.IsRadiusProcessed,
        T.IsAcsProcessed,
		T.IsFinalized,
        T.OFServiceId,
		T.IsServiceOrderProcessingCompleted
	FROM 
		(SELECT
			FSWO.FiberServiceWorkOrderId,
			FSWO.FiberServiceWorkOrderTypeId,
			FSWO.FiberServiceId,
			FSWO.FiberServiceWorkOrderStatusId,
			FSWO.OrderId,
			FSWO.OrderCodeOLO,
			FSWO.StartDateUtc,
			FSWO.UpdateDateUtc,
			FSWO.EndDateUtc,
			FSWO.CompletionDateUtc,
			FSWO.IsRadiusProcessed,
			FSWO.IsAcsProcessed,
			FSWO.IsFinalized,
            FSWO.OFServiceId,
			SOTP.Processed AS IsServiceOrderProcessingCompleted,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN FiberServiceWorkOrderId END ASC,
                    CASE WHEN @SortBy = 'FiberServiceWorkOrderId' AND @SortMode ='ASC' THEN FiberServiceWorkOrderId END ASC,
                    CASE WHEN @SortBy = 'FiberServiceWorkOrderId' AND @SortMode = 'DESC' THEN FiberServiceWorkOrderId END DESC,
                    CASE WHEN @SortBy = 'StartDateUtc' AND @SortMode = 'ASC' THEN StartDateUtc END ASC,
                    CASE WHEN @SortBy = 'StartDateUtc' AND @SortMode = 'DESC' THEN StartDateUtc END DESC,
                    CASE WHEN @SortBy = 'UpdateDateUtc' AND @SortMode = 'ASC' THEN UpdateDateUtc END ASC,
                    CASE WHEN @SortBy = 'UpdateDateUtc' AND @SortMode = 'DESC' THEN UpdateDateUtc END DESC,
                    CASE WHEN @SortBy = 'EndDateUtc' AND @SortMode = 'ASC' THEN EndDateUtc END ASC,
                    CASE WHEN @SortBy = 'EndDateUtc' AND @SortMode = 'DESC' THEN EndDateUtc END DESC
            ) AS RowNum
		FROM FiberServiceWorkOrders FSWO
		LEFT JOIN ServiceOrdersToProcess SOTP ON SOTP.ServiceId = FSWO.FiberServiceId AND SOTP.OrderId = FSWO.OrderId
		WHERE
			(@ServiceId IS NULL OR FSWO.FiberServiceId = @ServiceId)
			AND (@WorkOrderTypeId IS NULL OR FSWO.FiberServiceWorkOrderTypeId = @WorkOrderTypeId)
			AND (@OrderCodeOLO IS NULL OR FSWO.OrderCodeOLO = @OrderCodeOLO)
			AND (@OrderId IS NULL OR FSWO.OrderId = @OrderId)
		) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END