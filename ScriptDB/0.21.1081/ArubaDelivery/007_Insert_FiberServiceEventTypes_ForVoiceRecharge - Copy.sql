USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceRechargeCompleted')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (85, 'VoiceRechargeCompleted', 'MN', 'Voice Recharge Completed', 0)

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceRechargeFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (86, 'VoiceRechargeFailed', 'MN', 'Voice Recharge Failed', 0)

GO