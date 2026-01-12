USE [ArubaDelivery]
GO


-- FiberServiceRenewJobs

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'EInvoicingOrderQueueItemId')
BEGIN
    ALTER TABLE FiberServiceRenewJobs ADD EInvoicingOrderQueueItemId INT NULL
END
