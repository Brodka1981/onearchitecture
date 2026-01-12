USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

SET XACT_ABORT ON

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationNotStarted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (1, 'ActivationNotStarted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationStarted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (2, 'ActivationStarted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationAcquired')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (3, 'ActivationAcquired')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationAcquireFailed')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (4, 'ActivationAcquireFailed')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationAcquireSuspended')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (5, 'ActivationAcquireSuspended')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationAccepted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (6, 'ActivationAccepted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationAcceptFailed')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (7, 'ActivationAcceptFailed')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationAcceptSuspended')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (8, 'ActivationAcceptSuspended')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationCompleted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (9, 'ActivationCompleted')
		
	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationCompleteFailed')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (10, 'ActivationCompleteFailed')
		
	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationCancelStarted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (11, 'ActivationCancelStarted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ActivationCancelled')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (12, 'ActivationCancelled')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ModificationNotStarted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (13, 'ModificationNotStarted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ModificationStarted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (14, 'ModificationStarted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ModificationCompleted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (15, 'ModificationCompleted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ModificationFailed')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (16, 'ModificationFailed')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'DeactivationNotStarted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (17, 'DeactivationNotStarted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'DeactivationStarted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (18, 'DeactivationStarted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'DeactivationCompleted')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (19, 'DeactivationCompleted')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'DeactivationFailed')
		INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
		VALUES (20, 'DeactivationFailed')

COMMIT