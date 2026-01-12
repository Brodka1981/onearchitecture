USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @Id INT = 108

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceActivationStarted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceActivationStarted', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoicePortabilityStarted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoicePortabilityStarted', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNUserCreated')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNUserCreated', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNUserCreationFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNUserCreationFailed', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNConfigured')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNConfigured', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNConfigurationError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNConfigurationError', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceNPProcessStarted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceNPProcessStarted', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceNPProcessFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceNPProcessFailed', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNNPDocumentUploaded')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNNPDocumentUploaded', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNNPDocumentUploadError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNNPDocumentUploadError', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNNPDocumentValidated')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNNPDocumentValidated', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceNPProcessConfirmed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceNPProcessConfirmed', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceNPProcessCompleted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceNPProcessCompleted', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsConfigured')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsConfigured', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsConfigurationError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsConfigurationError', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsDeconfigured')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsDeconfigured', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsDeconfigurationError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsDeconfigurationError', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNPrenotificationSent')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNPrenotificationSent', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNPrenotificationError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNPrenotificationError', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNExecutionSent')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNExecutionSent', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNExecutionError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNExecutionError', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNUserDeleted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNUserDeleted', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNUserDeletionFailed')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNUserDeletionFailed', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNNPDocumentRejected')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNNPDocumentRejected', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNDocumentUploaded')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNDocumentUploaded', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNDocumentUploadError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNDocumentUploadError', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNActivateNumberCompleted')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNActivateNumberCompleted', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNActivateNumberError')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNActivateNumberError', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceActivationCancelled')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceActivationCancelled', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceActivationForced')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceActivationForced', 'ARU', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceNPProcessVerified')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceNPProcessVerified', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

-- ID gap
SET @Id = 148

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNActivateUri')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNActivateUri', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsCheckServiceStatus')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsCheckServiceStatus', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsRemoveFromVoiceGroup')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsRemoveFromVoiceGroup', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsDeleteConfiguration')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsDeleteConfiguration', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsDeviceReprovision')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsDeviceReprovision', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceAcsAddVoipConfiguration')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceAcsAddVoipConfiguration', 'ACS', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNBookVoipNumber')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNBookVoipNumber', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNBindAddressToNumber')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNBindAddressToNumber', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceMNDocumentRejected')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceMNDocumentRejected', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1

IF NOT EXISTS (SELECT * FROM dbo.FiberServiceEventTypes WHERE [Name] = 'VoiceNPProcessCancelled')
	INSERT INTO dbo.FiberServiceEventTypes(FiberServiceEventTypeId, [Name], Source, Operation, IsExternalSource) VALUES (@Id, 'VoiceNPProcessCancelled', 'MN', 'Voice Provisioning', 0)
SET @Id = @Id + 1
