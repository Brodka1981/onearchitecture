USE [ArubaDelivery]
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IsActivationAppointmentDateConfirmed')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN IsActivationAppointmentDateConfirmed
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'MigrationLinePhoneNumber')
BEGIN
	ALTER TABLE FiberServices DROP COLUMN MigrationLinePhoneNumber
END
