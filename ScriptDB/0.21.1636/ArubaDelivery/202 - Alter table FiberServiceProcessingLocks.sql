USE [ArubaDelivery]
GO


-- FiberServiceProcessingLocks

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProcessingLocks') AND [name] = 'ProcessingId')
BEGIN
    ALTER TABLE FiberServiceProcessingLocks ADD ProcessingId INT NULL
END