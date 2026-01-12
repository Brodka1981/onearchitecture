USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes]
(
    @FiberServiceCostSummaryReportInvoiceFileTemplateId INT
)
AS
BEGIN
    SELECT
        ST.[FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypeId],
        ST.[FiberServiceCostSummaryReportInvoiceFileTemplateId],
        ST.[SourceFiberServiceCostSummaryReportInvoiceFileTypeId]
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypes AS ST
    WHERE ST.FiberServiceCostSummaryReportInvoiceFileTemplateId = @FiberServiceCostSummaryReportInvoiceFileTemplateId
    ORDER BY ST.FiberServiceCostSummaryReportInvoiceFileTemplateSourceTypeId ASC;
END
GO
