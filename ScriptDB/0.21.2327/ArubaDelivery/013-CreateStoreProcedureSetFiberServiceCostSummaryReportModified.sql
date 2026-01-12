USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetFiberServiceCostSummaryReportModified]
(
   @FiberServiceCostSummaryReportId INT, 
   @LastModificationByUser VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberServiceCostSummaryReports SET LastModificationByUser = @LastModificationByUser, LastModificationOnUtc = GETUTCDATE() WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId

END
GO


