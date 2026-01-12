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
        [FiberServiceCostSummaryReportInvoiceFileTypeId], 
        [Name], 
        [Description], 
        [HeaderDescriptor], 
        [FiberServiceProviderId]
    FROM FiberServiceCostSummaryReportInvoiceFileTypes
    WHERE @FiberServiceCostSummaryReportInvoiceFileTypeId IS NULL 
          OR FiberServiceCostSummaryReportInvoiceFileTypeId = @FiberServiceCostSummaryReportInvoiceFileTypeId;
END
GO
