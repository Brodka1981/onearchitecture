USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderTypes] WHERE Name = 'VoiceRecharge')
	INSERT INTO FiberServiceWorkOrderTypes (FiberServiceWorkOrderTypeId, Name) VALUES (12, 'VoiceRecharge')

GO