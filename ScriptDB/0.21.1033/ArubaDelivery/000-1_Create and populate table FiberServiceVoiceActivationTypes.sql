USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceVoiceActivationTypes')
BEGIN

	CREATE TABLE FiberServiceVoiceActivationTypes(
		[FiberServiceVoiceActivationTypeId] [int] NOT NULL,
		[Name] [nvarchar](50) NOT NULL
	CONSTRAINT [PK_FiberServiceVoiceActivationTypes] PRIMARY KEY CLUSTERED (FiberServiceVoiceActivationTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceVoiceActivationTypes WHERE [Name] = 'NewActivation')
	INSERT INTO FiberServiceVoiceActivationTypes(FiberServiceVoiceActivationTypeId, [Name])
	VALUES (1, 'NewActivation')

IF NOT EXISTS (SELECT 1 FROM FiberServiceVoiceActivationTypes WHERE [Name] = 'Migration')
	INSERT INTO FiberServiceVoiceActivationTypes(FiberServiceVoiceActivationTypeId, [Name])
	VALUES (2, 'Migration')
