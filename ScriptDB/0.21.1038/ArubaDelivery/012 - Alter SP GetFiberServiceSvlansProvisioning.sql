USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceSvlansProvisioning')
    DROP PROCEDURE [dbo].[GetFiberServiceSvlansProvisioning]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceSvlansProvisioning]
(    
    @Pop VARCHAR(100) = NULL,
    @Kit VARCHAR(100) = NULL,
    @Svlan INT = NULL,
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
            CAST(NULL AS VARCHAR(100)) Pop,
            CAST(NULL AS VARCHAR(100)) Kit,
            CAST(NULL AS INT) Svlan,
            CAST(NULL AS INT) Uvlan,
            CAST(NULL AS VARCHAR(10)) DeliveryPop,
            CAST(NULL AS VARCHAR(50)) ProvisioningRequestCode,
            CAST(NULL AS VARCHAR(50)) ProvisioningOrderCode,
            CAST(NULL AS VARCHAR(50)) ProvisioningRequestType,
            CAST(NULL AS VARCHAR(20)) ProvisioningStatus,
            CAST(NULL AS DATETIME) ProvisioningRequestedOn,
            CAST(NULL AS DATETIME) ProvisioningCompletedOn,
            CAST(NULL AS DATETIME) ImportedOnUtc,
            CAST(NULL AS VARCHAR(MAX)) ImportedFilename
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM 
        (SELECT 
            Pop
        FROM FiberServiceSvlansProvisioning
        WHERE
            (@Pop IS NULL OR Pop = @Pop)
            AND (@Kit IS NULL OR Kit = @Kit)
            AND (@Svlan IS NULL OR Svlan = @Svlan)
        ) AS T

    SELECT
        T.Pop,
        T.Kit,
        T.Svlan,
        T.Uvlan,
        T.DeliveryPop,
        T.ProvisioningRequestCode,
        T.ProvisioningOrderCode,
        T.ProvisioningRequestType,
        T.ProvisioningStatus,
        T.ProvisioningRequestedOn,
        T.ProvisioningCompletedOn,
        T.ImportedOnUtc,
        T.ImportedFilename
    FROM
        (SELECT
            Pop,
            Kit,
            Svlan,
            Uvlan,
            DeliveryPop,
            ProvisioningRequestCode,
            ProvisioningOrderCode,
            ProvisioningRequestType,
            ProvisioningStatus,
            ProvisioningRequestedOn,
            ProvisioningCompletedOn,
            ImportedOnUtc,
            ImportedFilename,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN Pop END ASC,
                    CASE WHEN @SortBy = 'Pop' AND @SortMode ='ASC' THEN Pop END ASC,
                    CASE WHEN @SortBy = 'Pop' AND @SortMode ='DESC' THEN Pop END DESC,
                    CASE WHEN @SortBy = 'Kit' AND @SortMode = 'ASC' THEN Kit END ASC,
                    CASE WHEN @SortBy = 'Kit' AND @SortMode = 'DESC' THEN Kit END DESC,
                    CASE WHEN @SortBy = 'Svlan' AND @SortMode = 'ASC' THEN Svlan END ASC,
                    CASE WHEN @SortBy = 'Svlan' AND @SortMode = 'DESC' THEN Svlan END DESC,
                    CASE WHEN @SortBy = 'Uvlan' AND @SortMode = 'ASC' THEN Uvlan END ASC,
                    CASE WHEN @SortBy = 'Uvlan' AND @SortMode = 'DESC' THEN Uvlan END DESC,
                    CASE WHEN @SortBy = 'DeliveryPop' AND @SortMode = 'ASC' THEN DeliveryPop END ASC,
                    CASE WHEN @SortBy = 'DeliveryPop' AND @SortMode = 'DESC' THEN DeliveryPop END DESC,
                    CASE WHEN @SortBy = 'ProvisioningRequestCode' AND @SortMode = 'ASC' THEN ProvisioningRequestCode END ASC,
                    CASE WHEN @SortBy = 'ProvisioningRequestCode' AND @SortMode = 'DESC' THEN ProvisioningRequestCode END DESC,
                    CASE WHEN @SortBy = 'ProvisioningOrderCode' AND @SortMode = 'ASC' THEN ProvisioningOrderCode END ASC,
                    CASE WHEN @SortBy = 'ProvisioningOrderCode' AND @SortMode = 'DESC' THEN ProvisioningOrderCode END DESC,
                    CASE WHEN @SortBy = 'ProvisioningRequestType' AND @SortMode = 'ASC' THEN ProvisioningRequestType END ASC,
                    CASE WHEN @SortBy = 'ProvisioningRequestType' AND @SortMode = 'DESC' THEN ProvisioningRequestType END DESC,
                    CASE WHEN @SortBy = 'ProvisioningStatus' AND @SortMode = 'ASC' THEN ProvisioningStatus END ASC,
                    CASE WHEN @SortBy = 'ProvisioningStatus' AND @SortMode = 'DESC' THEN ProvisioningStatus END DESC,
                    CASE WHEN @SortBy = 'ProvisioningRequestedOn' AND @SortMode = 'ASC' THEN ProvisioningRequestedOn END ASC,
                    CASE WHEN @SortBy = 'ProvisioningRequestedOn' AND @SortMode = 'DESC' THEN ProvisioningRequestedOn END DESC,
                    CASE WHEN @SortBy = 'ProvisioningCompletedOn' AND @SortMode = 'ASC' THEN ProvisioningCompletedOn END ASC,
                    CASE WHEN @SortBy = 'ProvisioningCompletedOn' AND @SortMode = 'DESC' THEN ProvisioningCompletedOn END DESC
            ) AS RowNum
        FROM FiberServiceSvlansProvisioning
        WHERE
            (@Pop IS NULL OR Pop = @Pop)
            AND (@Kit IS NULL OR Kit = @Kit)
            AND (@Svlan IS NULL OR Svlan = @Svlan)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END