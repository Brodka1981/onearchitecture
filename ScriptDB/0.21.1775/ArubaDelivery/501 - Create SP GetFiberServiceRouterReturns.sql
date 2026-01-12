USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRouterReturns')
    DROP PROCEDURE [dbo].[GetFiberServiceRouterReturns]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRouterReturns]
(
    @OfResourceId VARCHAR(50) = NULL,
    @PickupCode VARCHAR(50) = NULL,
    @RouterReturnStatusId INT = NULL,
    @RouterReturnOrderId INT = NULL,
    @ServiceId INT = NULL,
    @OrderCustomerTypeId INT = NULL,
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
            CAST(NULL AS INT) AS RouterReturnId,
            CAST(NULL AS INT) AS ServiceId,
            CAST(NULL AS VARCHAR(50)) AS OFResourceId,
            CAST(NULL AS INT) AS RouterReturnOrderId,
            CAST(NULL AS DATETIME) AS ProcessingStartedOnUtc,
            CAST(NULL AS INT) AS RouterReturnStatusId,
            CAST(NULL AS NVARCHAR(50)) AS PickupCode,
            CAST(NULL AS DATETIME) AS PickupScheduledOnUtc,
            CAST(NULL AS DATETIME) AS ReturnedOnUtc,
            CAST(NULL AS BIT) AS IsCustomerUnreachable,
            CAST(NULL AS INT) AS OrderId,
            CAST(NULL AS INT) AS OrderCustomerTypeId,
            CAST(NULL AS INT) AS ChangeNumber
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM
        (
            SELECT
                FS.ServiceId
            FROM FiberServiceRouterReturns FSRR
            JOIN FiberServices FS ON FS.ServiceId = FSRR.FiberServiceId
            JOIN [Services] S ON S.ServiceID = FS.ServiceId
            JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FSRR.WorkOrderId
            WHERE                
                (@OfResourceId IS NULL OR  FS.OFResourceId LIKE '%' + @OfResourceId + '%')
                AND (@ServiceId IS NULL OR FS.ServiceId = @ServiceId)
                AND (@PickupCode IS NULL OR FSRR.PickupCode = @PickupCode)
                AND (@RouterReturnStatusId IS NULL OR FSWO.FiberServiceWorkOrderStatusId = @RouterReturnStatusId)
                AND (@RouterReturnOrderId IS NULL OR FSRR.OrderId = @RouterReturnOrderId)
                AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
        ) AS T

    SELECT
        RouterReturnId,
        ServiceId,
        OFResourceId,
        RouterReturnOrderId,
        ProcessingStartedOnUtc,
        RouterReturnStatusId,
        PickupCode,
        PickupScheduledOnUtc,
        ReturnedOnUtc,
        IsCustomerUnreachable,
        OrderId,
        OrderCustomerTypeId,
        ChangeNumber
    FROM
        (
            SELECT
                FSRR.RouterReturnId,
                FS.ServiceId,
                FS.OFResourceId,
                FSRR.OrderId AS RouterReturnOrderId,
                FSRR.ProcessingStartedOnUtc,
                FSWO.FiberServiceWorkOrderStatusId AS RouterReturnStatusId,
                FSRR.PickupCode,
                FSRR.PickupScheduledOnUtc,
                FSRR.ReturnedOnUtc,
                FSRR.IsCustomerUnreachable,
                S.OrderID,
                FS.FiberServiceOrderCustomerTypeId AS OrderCustomerTypeId,
                FSRR.ChangeNumber,
                ROW_NUMBER() OVER
                (
                    ORDER BY
                        CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN ProcessingStartedOnUtc END DESC,
                        CASE WHEN @SortBy = 'ProcessingStartedOnUtc' AND @SortMode = 'ASC' THEN ProcessingStartedOnUtc END ASC,
                        CASE WHEN @SortBy = 'ProcessingStartedOnUtc' AND @SortMode = 'DESC' THEN ProcessingStartedOnUtc END DESC,
                        CASE WHEN @SortBy = 'PickupScheduledOnUtc' AND @SortMode = 'ASC' THEN PickupScheduledOnUtc END ASC,
                        CASE WHEN @SortBy = 'PickupScheduledOnUtc' AND @SortMode = 'DESC' THEN PickupScheduledOnUtc END DESC,
                        CASE WHEN @SortBy = 'ReturnedOnUtc' AND @SortMode = 'ASC' THEN ReturnedOnUtc END ASC,
                        CASE WHEN @SortBy = 'ReturnedOnUtc' AND @SortMode = 'DESC' THEN ReturnedOnUtc END DESC
                ) AS RowNum
            FROM FiberServiceRouterReturns FSRR
            JOIN FiberServices FS ON FS.ServiceId = FSRR.FiberServiceId
            JOIN [Services] S ON S.ServiceID = FS.ServiceId
            JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceWorkOrderId = FSRR.WorkOrderId
            WHERE
               (@OfResourceId IS NULL OR  FS.OFResourceId LIKE '%' + @OfResourceId + '%')
                AND (@ServiceId IS NULL OR FS.ServiceId = @ServiceId)
                AND (@PickupCode IS NULL OR FSRR.PickupCode = @PickupCode)
                AND (@RouterReturnStatusId IS NULL OR FSWO.FiberServiceWorkOrderStatusId = @RouterReturnStatusId)
                AND (@RouterReturnOrderId IS NULL OR FSRR.OrderId = @RouterReturnOrderId)
                AND (@OrderCustomerTypeId IS NULL OR FS.FiberServiceOrderCustomerTypeId = @OrderCustomerTypeId)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END