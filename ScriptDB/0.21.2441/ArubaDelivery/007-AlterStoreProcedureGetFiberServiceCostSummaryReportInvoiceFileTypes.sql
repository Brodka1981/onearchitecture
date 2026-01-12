USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetFiberServiceCostSummaryReportInvoiceFileTypes]
(
   @FiberServiceCostSummaryReportInvoiceFileTypeId INT = NULL
)
AS
BEGIN
    SELECT 
        FT.[FiberServiceCostSummaryReportInvoiceFileTypeId],
        FT.[Name],
        FT.[Description],
        T.[HeaderDescriptor],
        T.[FiberServiceProviderId],
        FT.[FiberServiceCostSummaryReportInvoiceFileTemplateId],
        FT.[SortOrder],
        FT.[ExcelSheetName]
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTypes AS FT
    LEFT JOIN dbo.FiberServiceCostSummaryReportInvoiceFileTemplates AS T
        ON T.FiberServiceCostSummaryReportInvoiceFileTemplateId = FT.FiberServiceCostSummaryReportInvoiceFileTemplateId
    WHERE @FiberServiceCostSummaryReportInvoiceFileTypeId IS NULL 
          OR FT.FiberServiceCostSummaryReportInvoiceFileTypeId = @FiberServiceCostSummaryReportInvoiceFileTypeId;
END
GO
