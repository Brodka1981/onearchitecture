USE [ArubaDelivery]
GO


IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'IX_FiberServiceRenewJobs_FiberServiceId')
BEGIN
    DROP INDEX IX_FiberServiceRenewJobs_FiberServiceId ON FiberServiceRenewJobs;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'IX_FiberServiceRenewJobs_UniqueJob')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceRenewJobs_UniqueJob ON FiberServiceRenewJobs(FiberServiceId, EInvoicingOrderQueueItemId);
END
