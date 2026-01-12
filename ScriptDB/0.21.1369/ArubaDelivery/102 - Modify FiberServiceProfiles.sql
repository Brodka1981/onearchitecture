USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'ProviderInterfaceCode')
BEGIN
    ALTER TABLE FiberServiceProfiles ADD ProviderInterfaceCode VARCHAR(100) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'MaxDownloadMbps')
BEGIN
    ALTER TABLE FiberServiceProfiles ADD MaxDownloadMbps INT NULL -- CHANGE TO NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'MaxUploadMbps')
BEGIN
    ALTER TABLE FiberServiceProfiles ADD MaxUploadMbps INT NULL -- CHANGE TO NOT NULL
END