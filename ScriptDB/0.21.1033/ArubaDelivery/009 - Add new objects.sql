USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'VoiceAdditionalServiceId')
BEGIN
	ALTER TABLE FiberServices ADD VoiceAdditionalServiceId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_VoiceAdditionalService')
BEGIN
	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_VoiceAdditionalService FOREIGN KEY(VoiceAdditionalServiceId)
	REFERENCES FiberServiceAdditionalServices(FiberServiceAdditionalServiceId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_VoiceAdditionalService
END