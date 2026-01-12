USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'JobEnqueuedMessageId')
BEGIN
    ALTER TABLE FiberServiceRenewJobs ADD JobEnqueuedMessageId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'BatchProcessingDetails')
BEGIN
    ALTER TABLE FiberServiceRenewJobs ADD BatchProcessingDetails NVARCHAR(MAX) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceRenewJobs') AND [name] = 'UpdatedOnUtc')
BEGIN
    ALTER TABLE FiberServiceRenewJobs ADD UpdatedOnUtc DATETIME NULL
END