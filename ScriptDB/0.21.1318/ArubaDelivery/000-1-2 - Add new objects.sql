USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.FiberServiceVoices') AND name = N'FiberServiceVoiceProfileId')
BEGIN
	ALTER TABLE FiberServiceVoices ADD FiberServiceVoiceProfileId INT NOT NULL DEFAULT(1);
	ALTER TABLE FiberServiceVoices ADD CONSTRAINT FK_FiberServiceVoices_FiberServiceVoiceProfileId FOREIGN KEY (FiberServiceVoiceProfileId) REFERENCES FiberServiceVoiceProfiles(FiberServiceVoiceProfileId);
END
GO
