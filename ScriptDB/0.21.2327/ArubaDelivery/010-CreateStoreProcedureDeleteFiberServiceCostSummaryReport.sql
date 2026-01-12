USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[DeleteFiberServiceCostSummaryReport]
(
   @FiberServiceCostSummaryReportId INT
)
AS
BEGIN

    DELETE FiberServiceCostSummaryReports
	WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId
END
GO


