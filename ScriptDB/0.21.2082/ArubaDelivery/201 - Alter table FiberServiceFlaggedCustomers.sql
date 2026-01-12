USE [ArubaDelivery]
GO


-- FiberServiceFlaggedCustomers

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceFlaggedCustomers') AND [name] = 'FiscalCode')
BEGIN
    ALTER TABLE FiberServiceFlaggedCustomers ADD FiscalCode NVARCHAR(50) NULL
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceFlaggedCustomers') AND [name] = 'IX_FiberServiceFlaggedCustomers_OnceForFiscalCode')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceFlaggedCustomers_OnceForFiscalCode ON FiberServiceFlaggedCustomers(FlagId, FiscalCode) WHERE FiscalCode IS NOT NULL; 
END