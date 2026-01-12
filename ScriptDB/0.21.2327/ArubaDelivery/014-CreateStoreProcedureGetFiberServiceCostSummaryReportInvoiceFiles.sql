USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReportInvoiceFiles]
(
   @FiberServiceCostSummaryReportId INT
)
AS
BEGIN

	SELECT [FiberServiceCostSummaryReportInvoiceFileId]
		  ,[FiberServiceCostSummaryReportId]
		  ,[FiberServiceCostSummaryReportInvoiceFileTypeId]
		  ,[Code]
		  ,[ReferenceDate]
		  ,[FileName]
		  ,[UploadedOnUtc]
		  ,[FiberServiceCostSummaryReportInvoiceFileStatusId]
		  ,[TotalCost]
		  ,[ArubaCost]
		  ,[SeflowCost]
		  ,[UnknownCost]
	  FROM FiberServiceCostSummaryReportInvoiceFiles
	  WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId
END
GO


