USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[CreateFiberService]    Script Date: 11/06/2025 14:40:25 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetFiberServiceCostSummaryReportInvoiceFileProcessed]
(
   @FiberServiceCostSummaryReportInvoiceFileId INT, 
   @ArubaCost DECIMAL(18,4), 
   @SeflowCost DECIMAL(18,4), 
   @UnknownCost DECIMAL(18,4),
   @TotalCost DECIMAL(18,4)
)
AS
BEGIN

    UPDATE FiberServiceCostSummaryReportInvoiceFiles
		SET FiberServiceCostSummaryReportInvoiceFileStatusId = 3, ArubaCost = @ArubaCost, SeflowCost = @SeflowCost, UnknownCost = @UnknownCost, TotalCost = @TotalCost
		WHERE FiberServiceCostSummaryReportInvoiceFileId = @FiberServiceCostSummaryReportInvoiceFileId

END
GO


