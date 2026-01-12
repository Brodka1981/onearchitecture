USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceCostSummaryReportInvoiceFileProcessed')
    DROP PROCEDURE [dbo].[SetFiberServiceCostSummaryReportInvoiceFileProcessed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceCostSummaryReportInvoiceFileProcessed]
(
    @FiberServiceCostSummaryReportInvoiceFileId INT,
    @TotalCost DECIMAL(18,4),
    @ArubaCost DECIMAL(18,4),
    @SeflowCost DECIMAL(18,4),
    @EmployeeCost DECIMAL(18,4),
    @UnknownCost DECIMAL(18,4)
)
AS
BEGIN

    UPDATE FiberServiceCostSummaryReportInvoiceFiles
    SET FiberServiceCostSummaryReportInvoiceFileStatusId = 3,
        TotalCost = @TotalCost,
        ArubaCost = @ArubaCost,
        SeflowCost = @SeflowCost,
        EmployeeCost = @EmployeeCost,
        UnknownCost = @UnknownCost
    WHERE FiberServiceCostSummaryReportInvoiceFileId = @FiberServiceCostSummaryReportInvoiceFileId

END
