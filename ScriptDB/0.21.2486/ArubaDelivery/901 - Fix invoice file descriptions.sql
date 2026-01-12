USE [ArubaDelivery]
GO


UPDATE FiberServiceCostSummaryReportInvoiceFileTypes
SET [Description] = 'OpenStream C&D - Vendita'
WHERE [Name] = 'OpenStreamCdSale'

UPDATE FiberServiceCostSummaryReportInvoiceFileTypes
SET [Description] = 'OpenStream Bando Italia 1G - Vendita'
WHERE [Name] = 'OpenStreamItaly1gSale'
