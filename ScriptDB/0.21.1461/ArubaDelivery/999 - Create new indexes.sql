USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_FWe2eId_UniqueNotDismissed')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_FWe2eId_UniqueNotDismissed ON FiberServices(FWe2eId) WHERE (FWe2eId IS NOT NULL AND AreExternalIdsDismissed = 0);
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_OFResourceId_CosCode_UniqueNotDismissed')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_OFResourceId_CosCode_UniqueNotDismissed ON FiberServices(OFResourceId, CosCode) WHERE (OFResourceId IS NOT NULL AND CosCode IS NOT NULL AND AreExternalIdsDismissed = 0);
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_OFServiceId_UniqueNotDismissed')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_OFServiceId_UniqueNotDismissed ON FiberServices(OFServiceId) WHERE (OFServiceId IS NOT NULL AND AreExternalIdsDismissed = 0);
END
