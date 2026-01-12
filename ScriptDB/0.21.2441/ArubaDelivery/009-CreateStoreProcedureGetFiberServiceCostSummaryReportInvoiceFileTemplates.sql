USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReportInvoiceFileTemplates]
(
    @FiberServiceCostSummaryReportInvoiceFileTypeId INT = NULL
)
AS
BEGIN
    SELECT
        T.[FiberServiceCostSummaryReportInvoiceFileTemplateId],
        FT.[FiberServiceCostSummaryReportInvoiceFileTypeId],
        T.[Name],
        T.[Description],
        T.[HeaderDescriptor],
        T.[FiberServiceProviderId],
        T.[FixedAmountBillingObject],
        T.[IsFixedAmountTemplate]
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates AS T
    INNER JOIN dbo.FiberServiceCostSummaryReportInvoiceFileTypes AS FT
        ON FT.FiberServiceCostSummaryReportInvoiceFileTemplateId = T.FiberServiceCostSummaryReportInvoiceFileTemplateId
    WHERE @FiberServiceCostSummaryReportInvoiceFileTypeId IS NULL
          OR FT.FiberServiceCostSummaryReportInvoiceFileTypeId = @FiberServiceCostSummaryReportInvoiceFileTypeId;
END
GO
