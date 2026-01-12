USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReports]
(
   @FiberServiceCostSummaryReportStatusId INT = NULL,
   @YearFrom INT = NULL,
   @MonthFrom INT = NULL,
   @YearTo INT = NULL,
   @MonthTo INT = NULL,
   @SortBy VARCHAR(50) = NULL,
   @SortMode VARCHAR(4) = NULL,
   @CurrentPage INT = NULL,
   @PageSize INT = NULL,
   @TotalRecord INT = NULL OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF 1 = 2
    BEGIN
        SELECT
            CAST(NULL AS INT) FiberServiceCostSummaryReportId,
            CAST(NULL AS DATETIME) CreatedOnUtc,
            CAST(NULL AS DATETIME) LastModificationOnUtc,
            CAST(NULL AS DATETIME) ClosedOnUtc,
            CAST(NULL AS INT) [Year],
            CAST(NULL AS INT) [Month],
            CAST(NULL AS INT) FiberServiceCostSummaryReportStatusId,
            CAST(NULL AS NVARCHAR(50)) CreatedByUser,
            CAST(NULL AS NVARCHAR(50)) LastModificationByUser;
    END

    -- Total record count
    SELECT
        @TotalRecord = COUNT(1)
    FROM FiberServiceCostSummaryReports
    WHERE 
        (@FiberServiceCostSummaryReportStatusId IS NULL OR FiberServiceCostSummaryReportStatusId = @FiberServiceCostSummaryReportStatusId)
        AND (
            @YearFrom IS NULL 
            OR ([Year] > @YearFrom OR ([Year] = @YearFrom AND [Month] >= ISNULL(@MonthFrom, 1)))
        )
        AND (
            @YearTo IS NULL 
            OR ([Year] < @YearTo OR ([Year] = @YearTo AND [Month] <= ISNULL(@MonthTo, 12)))
        );

    -- Main query with dynamic sort
    SELECT *
    FROM (
        SELECT 
            T.[FiberServiceCostSummaryReportId],
            T.[CreatedOnUtc],
            T.[LastModificationOnUtc],
            T.[ClosedOnUtc],
            T.[Year],
            T.[Month],
            T.[FiberServiceCostSummaryReportStatusId],
            T.[CreatedByUser],
            T.[LastModificationByUser],
            ROW_NUMBER() OVER (
                ORDER BY
                    -- Dynamic sorting
                    CASE WHEN @SortBy = 'CreatedOnUtc' AND @SortMode = 'ASC' THEN T.CreatedOnUtc END ASC,
                    CASE WHEN @SortBy = 'CreatedOnUtc' AND @SortMode = 'DESC' THEN T.CreatedOnUtc END DESC,
                    -- Default fallback sorting
                    CASE WHEN @SortBy IS NULL THEN T.[Year] END DESC,
                    CASE WHEN @SortBy IS NULL THEN T.[Month] END DESC
            ) AS RowNum
        FROM FiberServiceCostSummaryReports T
        WHERE 
            (@FiberServiceCostSummaryReportStatusId IS NULL OR FiberServiceCostSummaryReportStatusId = @FiberServiceCostSummaryReportStatusId)
            AND (
                @YearFrom IS NULL 
                OR (T.[Year] > @YearFrom OR (T.[Year] = @YearFrom AND T.[Month] >= ISNULL(@MonthFrom, 1)))
            )
            AND (
                @YearTo IS NULL 
                OR (T.[Year] < @YearTo OR (T.[Year] = @YearTo AND T.[Month] <= ISNULL(@MonthTo, 12)))
            )
    ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= (@CurrentPage * @PageSize)))
    ORDER BY
        T.RowNum ASC;
END
GO
