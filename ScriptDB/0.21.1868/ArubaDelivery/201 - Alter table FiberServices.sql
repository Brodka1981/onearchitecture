USE [ArubaDelivery]
GO


-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ReferralCode')
BEGIN
    ALTER TABLE FiberServices ADD ReferralCode NVARCHAR(15) NULL
END
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_UniqueReferralCode')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_UniqueReferralCode ON FiberServices(ReferralCode) WHERE ReferralCode IS NOT NULL;
END