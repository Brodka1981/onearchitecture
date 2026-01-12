USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceKitParameters') AND [name] = 'IsPacPalEnabled')
BEGIN
    ALTER TABLE FiberServiceKitParameters ADD IsPacPalEnabled BIT NOT NULL DEFAULT(0)
END
