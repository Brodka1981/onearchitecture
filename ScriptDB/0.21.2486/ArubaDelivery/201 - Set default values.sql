USE [ArubaDelivery]
GO


UPDATE FiberServiceCostSummaryReportInvoiceFiles
SET EmployeeCost = 0
WHERE EmployeeCost IS NULL
