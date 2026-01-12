USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET XACT_ABORT ON
GO

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'ActivationNotStarted')
		INSERT INTO ServiceStatuses(ServiceStatusID, [Name]) VALUES (24, 'ActivationNotStarted')

COMMIT