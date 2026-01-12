USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRevertedSddOrders')
    DROP PROCEDURE [dbo].[GetFiberServiceRevertedSddOrders]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRevertedSddOrders]
(
    @OrderId INT = NULL,
    @ServiceId INT = NULL,
    @OfResourceId VARCHAR(50) = NULL,
    @ConnectivityStatusId INT = NULL,
    @IsProcessed BIT = NULL,
    @IsResolved BIT = NULL,
    @Login VARCHAR(50) = NULL,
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
            CAST(NULL AS INT) AS OrderId,
            CAST(NULL AS INT) AS ServiceId,
            CAST(NULL AS VARCHAR(50)) AS OfResourceId,
            CAST(NULL AS DATETIME) AS ActivationDate,
            CAST(NULL AS DATETIME) AS ExpirationDate,
            CAST(NULL AS BIT) AS IsAutoSuspensionEnabled,
            CAST(NULL AS INT) AS ConnectivityStatusId,
            CAST(NULL AS BIT) AS IsProcessed,
            CAST(NULL AS VARCHAR(50)) AS [Login],
            CAST(NULL AS VARCHAR(620)) AS Customer,
            CAST(NULL AS MONEY) AS TotalWithVat,
            CAST(NULL AS DATETIME) AS SuspensionDate,
            CAST(NULL AS DATETIME) AS DeactivationDate
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM
        (
            SELECT
                FSRSO.OrderId
            FROM FiberServiceRevertedSddOrders FSRSO
            JOIN FiberServices FS ON FS.ServiceId = FSRSO.FiberServiceId
            JOIN Services S ON S.ServiceID = FSRSO.FiberServiceId
            WHERE
                (@OrderId IS NULL OR FSRSO.OrderId = @OrderId)
                AND (@ServiceId IS NULL OR FSRSO.FiberServiceId = @ServiceId)
                AND (@OfResourceId IS NULL OR FS.OFResourceId = @OfResourceId)
                AND (@Login IS NULL OR S.[Login] = @Login)
                AND (@ConnectivityStatusId IS NULL OR FS.ConnectivityServiceStatusId = @ConnectivityStatusId)
                AND (@IsProcessed IS NULL OR FSRSO.IsProcessed = @IsProcessed)
                AND (@IsResolved IS NULL OR FSRSO.IsResolved = @IsResolved)
        ) AS T

    SELECT
        OrderId,
        ServiceId,
        OfResourceId,
        ActivationDate,
        ExpirationDate,
        IsAutoSuspensionEnabled,
        ConnectivityStatusId,
        IsProcessed,
        [Login],
        Customer,
        TotalWithVat,
        SuspensionDate,
        DeactivationDate
    FROM
        (
            SELECT
                FSRSO.OrderId,
                FSRSO.FiberServiceId AS ServiceId,
                FS.OfResourceId,
                S.ActivatedOnUtc AS ActivationDate,
                S.ExpiresOnUtc AS ExpirationDate,
                FS.IsAutoSuspensionEnabled,
                FS.ConnectivityServiceStatusId AS ConnectivityStatusId,
                FSRSO.IsProcessed,
                S.[Login],
                FSRSO.Customer,
                FSRSO.TotalWithVat,
                FSRSO.SuspensionDate,
                FSRSO.DeactivationDate,
                ROW_NUMBER() OVER
                (
                    ORDER BY
                        CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN FSRSO.DeactivationDate END ASC,
                        CASE WHEN @SortBy = 'DeactivationDate' AND @SortMode = 'ASC' THEN FSRSO.DeactivationDate END ASC,
                        CASE WHEN @SortBy = 'DeactivationDate' AND @SortMode = 'DESC' THEN FSRSO.DeactivationDate END DESC,
                        CASE WHEN @SortBy = 'SuspensionDate' AND @SortMode = 'ASC' THEN FSRSO.SuspensionDate END ASC,
                        CASE WHEN @SortBy = 'SuspensionDate' AND @SortMode = 'DESC' THEN FSRSO.SuspensionDate END DESC,
                        CASE WHEN @SortBy = 'OrderId' AND @SortMode ='ASC' THEN FSRSO.OrderId END ASC,
                        CASE WHEN @SortBy = 'OrderId' AND @SortMode = 'DESC' THEN FSRSO.OrderId END DESC,
                        CASE WHEN @SortBy = 'IsProcessed' AND @SortMode ='ASC' THEN FSRSO.IsProcessed END ASC,
                        CASE WHEN @SortBy = 'IsProcessed' AND @SortMode = 'DESC' THEN FSRSO.IsProcessed END DESC
                ) AS RowNum
            FROM FiberServiceRevertedSddOrders FSRSO
            JOIN FiberServices FS ON FS.ServiceId = FSRSO.FiberServiceId
            JOIN Services S ON S.ServiceID = FSRSO.FiberServiceId
            WHERE
                (@OrderId IS NULL OR FSRSO.OrderId = @OrderId)
                AND (@ServiceId IS NULL OR FSRSO.FiberServiceId = @ServiceId)
                AND (@OfResourceId IS NULL OR FS.OFResourceId = @OfResourceId)
                AND (@Login IS NULL OR S.[Login] = @Login)
                AND (@ConnectivityStatusId IS NULL OR FS.ConnectivityServiceStatusId = @ConnectivityStatusId)
                AND (@IsProcessed IS NULL OR FSRSO.IsProcessed = @IsProcessed)
                AND (@IsResolved IS NULL OR FSRSO.IsResolved = @IsResolved)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END