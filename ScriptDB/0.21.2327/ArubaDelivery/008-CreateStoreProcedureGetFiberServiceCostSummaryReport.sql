USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReport]
(
   @FiberServiceCostSummaryReportId INT
)
AS
BEGIN

	SET NOCOUNT ON

    SELECT [FiberServiceCostSummaryReportId]
      ,[CreatedOnUtc]
      ,[LastModificationOnUtc]
      ,[ClosedOnUtc]
      ,[Year]
      ,[Month]
      ,[FiberServiceCostSummaryReportStatusId]
      ,[CreatedByUser]
      ,[LastModificationByUser]
	FROM FiberServiceCostSummaryReports
	WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId

END
GO


