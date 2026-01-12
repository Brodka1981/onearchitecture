USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceActivationRequested')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (87, 'VoiceActivationRequested', 'ARU', 'Voice Provisioning', 0)

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceActivationPortabilityRequested')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (88, 'VoiceActivationPortabilityRequested', 'ARU', 'Voice Provisioning', 0)

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceActivated')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (89, 'VoiceActivated', 'ARU', 'Voice Provisioning', 0)

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceActivationFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (90, 'VoiceActivationFailed', 'ARU', 'Voice Provisioning', 0)

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceDeactivationRequested')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (91, 'VoiceDeactivationRequested', 'ARU', 'Voice Provisioning', 0)

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceDeactivated')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (92, 'VoiceDeactivated', 'ARU', 'Voice Provisioning', 0)

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceEventTypes] WHERE Name = 'VoiceDeactivationFailed')
	INSERT INTO FiberServiceEventTypes (FiberServiceEventTypeId, Name, Source, Operation, IsExternalSource) VALUES (93, 'VoiceDeactivationFailed', 'ARU', 'Voice Provisioning', 0)


GO