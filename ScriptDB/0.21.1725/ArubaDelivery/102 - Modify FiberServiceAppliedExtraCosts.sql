USE [ArubaDelivery]
GO

-- FiberServiceAppliedExtraCosts

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAppliedExtraCosts') AND [name] = 'IsCurrent')
BEGIN
    ALTER TABLE FiberServiceAppliedExtraCosts ADD IsCurrent BIT NOT NULL DEFAULT 1
END
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceAppliedExtraCosts') AND [name]='IX_FiberServiceAppliedExtraCosts_OneOfKindAtTime')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceAppliedExtraCosts_OneOfKindAtTime ON FiberServiceAppliedExtraCosts(FiberServiceId, FiberServiceExtraCostTypeId) WHERE IsCurrent = 1;
END
GO