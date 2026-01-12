USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderTypes] WHERE Name = 'VoiceActivation')
	INSERT INTO FiberServiceWorkOrderTypes (FiberServiceWorkOrderTypeId, Name) VALUES (13, 'VoiceActivation')

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderTypes] WHERE Name = 'VoiceDeactivation')
	INSERT INTO FiberServiceWorkOrderTypes (FiberServiceWorkOrderTypeId, Name) VALUES (14, 'VoiceDeactivation')

GO