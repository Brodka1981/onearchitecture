USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVouchersUsageSummary')
    DROP PROCEDURE [dbo].[GetFiberServiceVouchersUsageSummary]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceVouchersUsageSummary]
(
    @CampaignId INT = NULL,
    @VoucherCode NVARCHAR(255) = NULL,
    @IncludeNotActivated BIT = NULL,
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
            CAST(NULL AS INT) OrderId,
            CAST(NULL AS NVARCHAR(255)) CampaignCode,
            CAST(NULL AS NVARCHAR(255)) CampaignDescription,
            CAST(NULL AS NVARCHAR(255)) Affiliated,
            CAST(NULL AS NVARCHAR(255)) VoucherCode,
            CAST(NULL AS INT) ConnectivityStatusId,
            CAST(NULL AS DATETIME) OrderDateUtc,
            CAST(NULL AS DATETIME) ActivationDateUtc
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM FiberServiceAppliedDiscounts AD
    JOIN FiberServices FS ON FS.ServiceId = AD.FiberServiceId
    JOIN [Services] S ON S.ServiceID = FS.ServiceId
    JOIN FiberServiceDiscountTypes DT ON DT.DiscountCode = AD.DiscountCode
    JOIN FiberServiceDiscountVoucherCampaigns DVC ON DVC.DiscountVoucherCampaignId = DT.DiscountVoucherCampaignId
    WHERE
        DT.IsVoucher = 1
        AND (@CampaignId IS NULL OR DVC.DiscountVoucherCampaignId = @CampaignId)
        AND (@VoucherCode IS NULL OR AD.VoucherCode = @VoucherCode)
        AND (@IncludeNotActivated = 1 OR S.ActivatedOnUtc IS NOT NULL)

    SELECT
        T.OrderId,
        T.CampaignCode,
        T.CampaignDescription,
        T.Affiliated,
        T.VoucherCode,
        T.ConnectivityStatusId,
        T.OrderDateUtc,
        T.ActivationDateUtc
    FROM
        (SELECT
            S.OrderID AS OrderId,
            DVC.CampaignCode,
            DVC.[Description] AS CampaignDescription,
            DVC.Affiliated,
            AD.VoucherCode,
            FS.ConnectivityServiceStatusId AS ConnectivityStatusId,
            S.CreatedOnUtc AS OrderDateUtc,
            S.ActivatedOnUtc AS ActivationDateUtc,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN S.OrderID END DESC,
                    CASE WHEN @SortBy = 'OrderId' AND @SortMode ='ASC' THEN S.OrderID END ASC,
                    CASE WHEN @SortBy = 'OrderId' AND @SortMode ='DESC' THEN S.OrderID END DESC,
                    CASE WHEN @SortBy = 'OrderDateUtc' AND @SortMode = 'ASC' THEN S.CreatedOnUtc END ASC,
                    CASE WHEN @SortBy = 'OrderDateUtc' AND @SortMode = 'DESC' THEN S.CreatedOnUtc END DESC,
                    CASE WHEN @SortBy = 'ActivationDateUtc' AND @SortMode = 'ASC' THEN S.ActivatedOnUtc END ASC,
                    CASE WHEN @SortBy = 'ActivationDateUtc' AND @SortMode = 'DESC' THEN S.ActivatedOnUtc END DESC
            ) AS RowNum
        FROM FiberServiceAppliedDiscounts AD
        JOIN FiberServices FS ON FS.ServiceId = AD.FiberServiceId
        JOIN [Services] S ON S.ServiceID = FS.ServiceId
        JOIN FiberServiceDiscountTypes DT ON DT.DiscountCode = AD.DiscountCode
        JOIN FiberServiceDiscountVoucherCampaigns DVC ON DVC.DiscountVoucherCampaignId = DT.DiscountVoucherCampaignId
        WHERE
            DT.IsVoucher = 1
            AND (@CampaignId IS NULL OR DVC.DiscountVoucherCampaignId = @CampaignId)
            AND (@VoucherCode IS NULL OR AD.VoucherCode = @VoucherCode)
            AND (@IncludeNotActivated = 1 OR S.ActivatedOnUtc IS NOT NULL)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END