USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceSvlans')
    DROP PROCEDURE [dbo].[GetFiberServiceSvlans]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceSvlans]
(
    @Pop VARCHAR(100) = NULL,
    @Kit VARCHAR(100) = NULL,
    @Svlan INT = NULL,
    @FiberServiceConnectionTypeId INT = NULL,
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
            CAST(NULL AS INT) ProviderId,
            CAST(NULL AS INT) ConnectionTypeId,
            CAST(NULL AS BIT) IsActive,
            CAST(NULL AS INT) [Priority]
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM 
        (SELECT 
            FSP.Pop
        FROM FiberServiceSvlans FSS
		JOIN FiberServicePops FSP ON FSP.Pop = FSS.Pop
		JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FSP.FiberServiceConnectionTypeId
        WHERE
            (@Pop IS NULL OR FSP.Pop = @Pop)
            AND (@Kit IS NULL OR FSS.Kit = @Kit)
            AND (@Svlan IS NULL OR FSS.Svlan = @Svlan)
            AND (@FiberServiceConnectionTypeId IS NULL OR FSCT.FiberServiceConnectionTypeId = @FiberServiceConnectionTypeId)
        ) AS T

    SELECT
        T.Pop,
        T.Kit,
        T.Svlan,
		T.ProviderId,
		T.ConnectionTypeId,
        T.IsActive,
        T.Priority
    FROM
        (SELECT
            FSP.Pop,
            FSS.Kit,
            FSS.Svlan,
			FSCT.FiberServiceProviderId AS ProviderId,
			FSCT.FiberServiceConnectionTypeId AS ConnectionTypeId,
            FSS.IsActive,
            FSS.[Priority],
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN FSP.Pop END ASC,
                    CASE WHEN @SortBy = 'Pop' AND @SortMode ='ASC' THEN FSP.Pop END ASC,
                    CASE WHEN @SortBy = 'Pop' AND @SortMode ='DESC' THEN FSP.Pop END DESC,
                    CASE WHEN @SortBy = 'Kit' AND @SortMode = 'ASC' THEN FSS.Kit END ASC,
                    CASE WHEN @SortBy = 'Kit' AND @SortMode = 'DESC' THEN FSS.Kit END DESC
            ) AS RowNum
        FROM FiberServiceSvlans FSS
		JOIN FiberServicePops FSP ON FSP.Pop = FSS.Pop
		JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FSP.FiberServiceConnectionTypeId
        WHERE
            (@Pop IS NULL OR FSP.Pop = @Pop)
            AND (@Kit IS NULL OR FSS.Kit = @Kit)
            AND (@Svlan IS NULL OR FSS.Svlan = @Svlan)
            AND (@FiberServiceConnectionTypeId IS NULL OR FSCT.FiberServiceConnectionTypeId = @FiberServiceConnectionTypeId)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END