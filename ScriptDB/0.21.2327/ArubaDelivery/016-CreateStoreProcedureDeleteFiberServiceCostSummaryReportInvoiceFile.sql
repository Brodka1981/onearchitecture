USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[DeleteFiberServiceCostSummaryReportInvoiceFile]
(
           @FiberServiceCostSummaryReportId INT,
           @FiberServiceCostSummaryReportInvoiceFileTypeId INT
)
AS
BEGIN

	DELETE [dbo].[FiberServiceCostSummaryReportInvoiceFiles] 
		WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId
		AND FiberServiceCostSummaryReportInvoiceFileTypeId = @FiberServiceCostSummaryReportInvoiceFileTypeId
END
GO


