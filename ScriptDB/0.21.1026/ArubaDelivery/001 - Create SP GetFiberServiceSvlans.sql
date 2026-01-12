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
    @Pop VARCHAR(10) = NULL,
    @Kit VARCHAR(10) = NULL,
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
            CAST(NULL AS VARCHAR(10)) Pop,
            CAST(NULL AS VARCHAR(10)) Kit,
            CAST(NULL AS INT) Svlan,
            CAST(NULL AS BIT) IsActive,
            CAST(NULL AS INT) Priority
    END

    SELECT
        @TotalRecord = COUNT(1)
    FROM 
        (SELECT 
            Pop
        FROM FiberServiceSvlans
        WHERE
            (@Pop IS NULL OR Pop = @Pop)
            AND (@Kit IS NULL OR Kit = @Kit)
            AND (@Svlan IS NULL OR Svlan = @Svlan)
        ) AS T

    SELECT
        T.Pop,
        T.Kit,
        T.Svlan,
        T.IsActive,
        T.Priority
    FROM
        (SELECT
            Pop,
            Kit,
            Svlan,
            IsActive,
            Priority,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN Pop END ASC,
                    CASE WHEN @SortBy = 'Pop' AND @SortMode ='ASC' THEN Pop END ASC,
                    CASE WHEN @SortBy = 'Pop' AND @SortMode ='DESC' THEN Pop END DESC,
                    CASE WHEN @SortBy = 'Kit' AND @SortMode = 'ASC' THEN Kit END ASC,
                    CASE WHEN @SortBy = 'Kit' AND @SortMode = 'DESC' THEN Kit END DESC
            ) AS RowNum
        FROM FiberServiceSvlans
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