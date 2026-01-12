USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceConnectionTypes') AND [name] = 'ProviderProvisioningCode')
BEGIN
    ALTER TABLE FiberServiceConnectionTypes ADD ProviderProvisioningCode VARCHAR(100) NULL
END