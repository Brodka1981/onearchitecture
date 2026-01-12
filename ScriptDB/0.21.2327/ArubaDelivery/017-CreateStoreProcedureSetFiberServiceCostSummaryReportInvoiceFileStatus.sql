USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetFiberServiceCostSummaryReportInvoiceFileStatus]
(
          @FiberServiceCostSummaryReportInvoiceFileId INT,
		  @FiberServiceCostSummaryReportInvoiceFileStatusId INT
)
AS
BEGIN

	UPDATE [dbo].[FiberServiceCostSummaryReportInvoiceFiles] 
	    SET FiberServiceCostSummaryReportInvoiceFileStatusId  = @FiberServiceCostSummaryReportInvoiceFileStatusId
		WHERE FiberServiceCostSummaryReportInvoiceFileId = @FiberServiceCostSummaryReportInvoiceFileId
END
GO


