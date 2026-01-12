USE [ArubaDelivery];
GO

IF NOT EXISTS (
    SELECT 1
    FROM [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
    WHERE [FiberServiceCostSummaryReportInvoiceFileTypeId] = 21
)
BEGIN
    INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[FiberServiceCostSummaryReportInvoiceFileTemplateId]
           ,[SortOrder]
           ,[ExcelSheetName])
     VALUES
           (21
           ,'OpenStreamItaly1gAdditionalServices'
           ,'OpenStream Bando Italia 1G - Servizi Aggiuntivi'
           ,5
           ,65
           ,'BI1G_Servizi Agg');

END
GO
