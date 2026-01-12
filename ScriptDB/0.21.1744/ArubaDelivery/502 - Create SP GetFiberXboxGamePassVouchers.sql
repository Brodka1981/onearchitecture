USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberXboxGamePassVouchers')
    DROP PROCEDURE [dbo].[GetFiberXboxGamePassVouchers]
GO

CREATE PROCEDURE [dbo].[GetFiberXboxGamePassVouchers]
(
    @ServiceId INT = NULL,
    @OfResourceId VARCHAR(50) = NULL,
    @SerialNumber NVARCHAR(100) = NULL,
    @VoucherStatusId INT = NULL,
    @IncludeNotActiveFibers BIT = 0,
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
            CAST(NULL AS INT) AS VoucherId,
            CAST(NULL AS INT) AS ServiceId,
            CAST(NULL AS VARCHAR(50)) AS OFResourceId,
            CAST(NULL AS INT) AS OrderId,
            CAST(NULL AS DATETIME) AS RequestedOnUtc,
            CAST(NULL AS INT) AS VoucherStatusId,
            CAST(NULL AS NVARCHAR(100)) AS SerialNumber,
            CAST(NULL AS NVARCHAR(255)) AS PinCode,
            CAST(NULL AS DATETIME) AS GeneratedOnUtc,
            CAST(NULL AS DATETIME) AS RevokedOnUtc,
            CAST(NULL AS BIT) AS IsProcessed,
            CAST(NULL AS BIT) AS IsAborted
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM
        (
            SELECT
                FS.ServiceId
            FROM FiberXboxGamePassVouchers FXGPV
            JOIN FiberServices FS ON FS.ServiceId = FXGPV.FiberServiceId
            WHERE
                (@IncludeNotActiveFibers = 1 OR FS.OFResourceId IS NOT NULL)
                AND (@ServiceId IS NULL OR FS.ServiceId = @ServiceId)
                AND (@OfResourceId IS NULL OR FS.OFResourceId = @OfResourceId)
                AND (@SerialNumber IS NULL OR FXGPV.SerialNumber = @SerialNumber)
                AND (@VoucherStatusId IS NULL OR FXGPV.VoucherStatusId = @VoucherStatusId)
        ) AS T

    SELECT
        VoucherId,
        ServiceId,
        OFResourceId,
        OrderId,
        RequestedOnUtc,
        VoucherStatusId,
        SerialNumber,
        PinCode,
        GeneratedOnUtc,
        RevokedOnUtc,
        IsProcessed,
        IsAborted
    FROM
        (
            SELECT
                FXGPV.VoucherId,
                FS.ServiceId,
                FS.OFResourceId,
                FXGPV.OrderId,
                FXGPV.RequestedOnUtc,
                FXGPV.VoucherStatusId,
                FXGPV.SerialNumber,
                FXGPV.PinCode,
                FXGPV.GeneratedOnUtc,
                FXGPV.RevokedOnUtc,
                FXGPV.IsProcessed,
                FXGPV.IsAborted,
                ROW_NUMBER() OVER
                (
                    ORDER BY
                        CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN RequestedOnUtc END ASC,
                        CASE WHEN @SortBy = 'RequestedOnUtc' AND @SortMode = 'ASC' THEN RequestedOnUtc END ASC,
                        CASE WHEN @SortBy = 'RequestedOnUtc' AND @SortMode = 'DESC' THEN RequestedOnUtc END DESC
                ) AS RowNum
            FROM FiberXboxGamePassVouchers FXGPV
            JOIN FiberServices FS ON FS.ServiceId = FXGPV.FiberServiceId
            WHERE
                (@IncludeNotActiveFibers = 1 OR FS.OFResourceId IS NOT NULL)
                AND (@ServiceId IS NULL OR FS.ServiceId = @ServiceId)
                AND (@OfResourceId IS NULL OR FS.OFResourceId = @OfResourceId)
                AND (@SerialNumber IS NULL OR FXGPV.SerialNumber = @SerialNumber)
                AND (@VoucherStatusId IS NULL OR FXGPV.VoucherStatusId = @VoucherStatusId)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END