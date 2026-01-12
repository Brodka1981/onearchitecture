USE [ArubaDelivery]
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_FWe2eId')
BEGIN
    DROP INDEX IX_FiberServices_FWe2eId ON FiberServices
END

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_OFResourceId_CosCode')
BEGIN
    DROP INDEX IX_FiberServices_OFResourceId_CosCode ON FiberServices
END

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_OFServiceId')
BEGIN
    DROP INDEX IX_FiberServices_OFServiceId ON FiberServices
END
