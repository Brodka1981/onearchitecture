USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

SET XACT_ABORT ON

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationRequestSent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (1, 'ActivationRequestSent', 'OLO', 'OLO_ActivationSetup_OpenStream')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationAcquired')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (2, 'ActivationAcquired', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationAcquireFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (3, 'ActivationAcquireFailed', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationAccepted')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (4, 'ActivationAccepted', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationAcceptFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (5, 'ActivationAcceptFailed', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationSuspended')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (6, 'ActivationSuspended', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationResumeRequestSent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (7, 'ActivationResumeRequestSent', 'OLO', 'OLO_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationResumed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (8, 'ActivationResumed', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'DacModificationRequestSent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (9, 'DacModificationRequestSent', 'OLO', 'OLO_Reschedule')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'DacConfirmed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (10, 'DacConfirmed', 'OF', 'OF_Reschedule')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationCancelRequestSent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (11, 'ActivationCancelRequestSent', 'OLO', 'OLO_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationCancelled')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (12, 'ActivationCancelled', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineActivated')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (13, 'LineActivated', 'OF', 'OF_CompletionOrder_OpenStream')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineActivationFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (14, 'LineActivationFailed', 'OF', 'OF_CompletionOrder_OpenStream')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineDeactivationRequestSent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (15, 'LineDeactivationRequestSent', 'OLO', 'OLO_DeactivationOrder')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineDeactivated')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (16, 'LineDeactivated', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineDeactivationFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (17, 'LineDeactivationFailed', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineModificationRequestSent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (18, 'LineModificationRequestSent', 'OLO', 'OLO_ChangeSetup_OpenStream')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineModified')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (19, 'LineModified', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineModificationFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (20, 'LineModificationFailed', 'OF', 'OF_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserCreated')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (21, 'RadiusUserCreated', 'OLO', 'Radius Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserCreateFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (22, 'RadiusUserCreateFailed', 'OLO', 'Radius Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserGroupUpdated')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (23, 'RadiusUserGroupUpdated', 'OLO', 'Radius Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserGroupUpdateFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (24, 'RadiusUserGroupUpdateFailed', 'OLO', 'Radius Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserDeleted')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (25, 'RadiusUserDeleted', 'OLO', 'Radius Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserDeleteFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (26, 'RadiusUserDeleteFailed', 'OLO', 'Radius Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'AcsConfigurationCreated')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (27, 'AcsConfigurationCreated', 'OLO', 'ACS Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'AcsConfigurationCreateFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (28, 'AcsConfigurationCreateFailed', 'OLO', 'ACS Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'AcsConfigurationDeleted')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (29, 'AcsConfigurationDeleted', 'OLO', 'ACS Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'AcsConfigurationDeleteFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (30, 'AcsConfigurationDeleteFailed', 'OLO', 'ACS Provisioning')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationRequestFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (31, 'ActivationRequestFailed', 'OLO', 'OLO_ActivationSetup_OpenStream')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationResumeRequestFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (32, 'ActivationResumeRequestFailed', 'OLO', 'OLO_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'DacModificationRequestFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (33, 'DacModificationRequestFailed', 'OLO', 'OLO_Reschedule')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'ActivationCancelRequestFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (34, 'ActivationCancelRequestFailed', 'OLO', 'OLO_StatusUpdate')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineDeactivationRequestFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (35, 'LineDeactivationRequestFailed', 'OLO', 'OLO_DeactivationOrder')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineModificationRequestFailed')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (36, 'LineModificationRequestFailed', 'OLO', 'OLO_ChangeSetup_OpenStream')


	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'UnknownCompletionOrderEvent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (901, 'UnknownCompletionOrderEvent', 'OF', 'OF_CompletionOrder_OpenStream')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'UnknownRescheduleEvent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (902, 'UnknownRescheduleEvent', 'OF', 'OF_Reschedule')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'UnknownStatusUpdateEvent')
		INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
		VALUES (903, 'UnknownStatusUpdateEvent', 'OF', 'OF_StatusUpdate')

COMMIT