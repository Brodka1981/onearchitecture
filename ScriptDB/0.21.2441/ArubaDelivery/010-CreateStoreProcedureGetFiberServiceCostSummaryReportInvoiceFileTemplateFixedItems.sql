USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReportInvoiceFileTemplateFixedItems]
(
    @FiberServiceCostSummaryReportInvoiceFileTemplateId INT
)
AS
BEGIN
    SELECT
        FI.[FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId],
        FI.[FiberServiceCostSummaryReportInvoiceFileTemplateId],
        FI.[Name],
        FI.[DisplayName],
        FI.[UnitAmount],
        FI.[RequiresCgnat],
        FI.[MaxMonthsFromActivation],
        FI.[SortOrder],
        FI.[IsActive]
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems AS FI
    WHERE FI.FiberServiceCostSummaryReportInvoiceFileTemplateId = @FiberServiceCostSummaryReportInvoiceFileTemplateId
      AND FI.IsActive = 1
    ORDER BY FI.SortOrder ASC, FI.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId ASC;
END
GO
