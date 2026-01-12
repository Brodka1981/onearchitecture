USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetFiberServiceCostSummaryReportStatus]
(
   @FiberServiceCostSummaryReportId INT, 
   @FiberServiceCostSummaryReportStatusId INT
)
AS
BEGIN

    UPDATE FiberServiceCostSummaryReports SET FiberServiceCostSummaryReportStatusId = @FiberServiceCostSummaryReportStatusId WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId

END
GO