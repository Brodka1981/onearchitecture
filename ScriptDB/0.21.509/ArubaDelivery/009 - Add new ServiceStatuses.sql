USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

SET XACT_ABORT ON

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'NotActive')
		INSERT INTO ServiceStatuses(ServiceStatusID, [Name])
		VALUES (17, 'NotActive')

	IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'ActivationSuspension')
		INSERT INTO ServiceStatuses(ServiceStatusID, [Name])
		VALUES (18, 'ActivationSuspension')

	IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'ActivationStopping')
		INSERT INTO ServiceStatuses(ServiceStatusID, [Name])
		VALUES (19, 'ActivationStopping')

	IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'ActivationCanceled')
		INSERT INTO ServiceStatuses(ServiceStatusID, [Name])
		VALUES (20, 'ActivationCanceled')

COMMIT