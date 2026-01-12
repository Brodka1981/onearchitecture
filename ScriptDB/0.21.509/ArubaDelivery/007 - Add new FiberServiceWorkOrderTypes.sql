USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

SET XACT_ABORT ON

BEGIN TRANSACTION

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'Activation')
		INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
		VALUES (1, 'Activation')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'Modification')
		INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
		VALUES (2, 'Modification')

	IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'Deactivation')
		INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
		VALUES (3, 'Deactivation')

COMMIT