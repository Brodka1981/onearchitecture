USE [ArubaDelivery]
GO


IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'MaxDownloadMbps' AND is_nullable = 1)
BEGIN
    ALTER TABLE FiberServiceProfiles ALTER COLUMN MaxDownloadMbps INT NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'MaxUploadMbps' AND is_nullable = 1)
BEGIN
    ALTER TABLE FiberServiceProfiles ALTER COLUMN MaxUploadMbps INT NOT NULL
END