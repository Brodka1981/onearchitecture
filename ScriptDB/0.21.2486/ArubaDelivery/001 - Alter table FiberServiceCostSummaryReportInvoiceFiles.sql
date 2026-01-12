USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceCostSummaryReportInvoiceFiles') AND [name] = 'EmployeeCost')
BEGIN
    ALTER TABLE FiberServiceCostSummaryReportInvoiceFiles ADD EmployeeCost DECIMAL(18,4) NULL
END
