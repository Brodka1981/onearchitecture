USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

SET XACT_ABORT ON

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'WaitingForPayment')
		INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
		VALUES (1, 'WaitingForPayment')

	IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'Activating')
		INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
		VALUES (2, 'Activating')

	IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'ActivationCancelled')
		INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
		VALUES (3, 'ActivationCancelled')

	IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'ActivationFailed')
		INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
		VALUES (4, 'ActivationFailed')

	IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'Active')
		INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
		VALUES (5, 'Active')

	IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'Suspended')
		INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
		VALUES (6, 'Suspended')

	IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'Deactivated')
		INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
		VALUES (7, 'Deactivated')

COMMIT