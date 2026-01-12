USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetFiberServiceCostSummaryReportClosed]
(
   @FiberServiceCostSummaryReportId INT
)
AS
BEGIN

    UPDATE FiberServiceCostSummaryReports SET FiberServiceCostSummaryReportStatusId = 6, ClosedOnUtc = GETUTCDATE() WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId

END
GO


