USE [ArubaDelivery]
GO


-- FiberServices
    
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ParentalControlSettingId')
BEGIN
    ALTER TABLE FiberServices ADD ParentalControlSettingId INT NULL
END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_FiberServiceParentalControlSettings')
BEGIN
    ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceParentalControlSettings FOREIGN KEY(ParentalControlSettingId)
    REFERENCES FiberServiceParentalControlSettings (ParentalControlSettingId)

    ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceParentalControlSettings
END