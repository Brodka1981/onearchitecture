USE ArubaDelivery
GO

UPDATE [dbo].[FiberServiceCostSummaryReportDataCollections] SET ItemDescription = 'BngLicenseCost'
 WHERE ItemDescription = 'BngLicenseCostCost'