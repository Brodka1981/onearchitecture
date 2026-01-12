USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceCostSummaryReportInvoiceFiles')
    DROP PROCEDURE [dbo].[GetFiberServiceCostSummaryReportInvoiceFiles]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceCostSummaryReportInvoiceFiles]
(
    @FiberServiceCostSummaryReportId INT
)
AS
BEGIN

    SELECT
        FiberServiceCostSummaryReportInvoiceFileId,
        FiberServiceCostSummaryReportId,
        FiberServiceCostSummaryReportInvoiceFileTypeId,
        Code,
        ReferenceDate,
        [FileName],
        UploadedOnUtc,
        FiberServiceCostSummaryReportInvoiceFileStatusId,
        TotalCost,
        ArubaCost,
        SeflowCost,
        EmployeeCost,
        UnknownCost
    FROM FiberServiceCostSummaryReportInvoiceFiles
    WHERE FiberServiceCostSummaryReportId = @FiberServiceCostSummaryReportId

END
