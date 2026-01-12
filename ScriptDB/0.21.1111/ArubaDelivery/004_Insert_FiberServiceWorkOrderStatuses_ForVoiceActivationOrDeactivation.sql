USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceActivationNotStarted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (63, 'VoiceActivationNotStarted')

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceActivationStarted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (64, 'VoiceActivationStarted')

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceActivationCompleted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (65, 'VoiceActivationCompleted')
	
IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceDeactivationNotStarted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (66, 'VoiceDeactivationNotStarted')

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceDeactivationStarted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (67, 'VoiceDeactivationStarted')

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderStatuses] WHERE Name = 'VoiceDeactivationCompleted')
	INSERT INTO FiberServiceWorkOrderStatuses (FiberServiceWorkOrderStatusId, Name) VALUES (68, 'VoiceDeactivationCompleted')

GO