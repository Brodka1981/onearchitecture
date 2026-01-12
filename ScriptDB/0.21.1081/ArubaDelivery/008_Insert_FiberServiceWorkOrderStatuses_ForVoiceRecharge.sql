USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceRechargeNotStarted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (60, 'VoiceRechargeNotStarted')

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceRechargeCompleted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (61, 'VoiceRechargeCompleted')

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceRechargeFailed')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (62, 'VoiceRechargeFailed')

GO