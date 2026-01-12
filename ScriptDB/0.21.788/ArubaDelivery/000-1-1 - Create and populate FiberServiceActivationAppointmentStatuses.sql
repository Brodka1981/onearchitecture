USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceActivationAppointmentStatuses')
BEGIN

	CREATE TABLE FiberServiceActivationAppointmentStatuses(
		FiberServiceActivationAppointmentStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
		IsConfirmed BIT NOT NULL
	CONSTRAINT [PK_FiberServiceActivationAppointmentStatuses] PRIMARY KEY (FiberServiceActivationAppointmentStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationAppointmentStatuses WHERE [Name] = 'DeliveryNotConfirmed')
	INSERT INTO FiberServiceActivationAppointmentStatuses(FiberServiceActivationAppointmentStatusId, [Name], IsConfirmed)
	VALUES (1, 'DeliveryNotConfirmed', 0)

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationAppointmentStatuses WHERE [Name] = 'DeliveryConfirmed')
	INSERT INTO FiberServiceActivationAppointmentStatuses(FiberServiceActivationAppointmentStatusId, [Name], IsConfirmed)
	VALUES (2, 'DeliveryConfirmed', 1)

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationAppointmentStatuses WHERE [Name] = 'MigrationNotConfirmed')
	INSERT INTO FiberServiceActivationAppointmentStatuses(FiberServiceActivationAppointmentStatusId, [Name], IsConfirmed)
	VALUES (3, 'MigrationNotConfirmed', 0)

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationAppointmentStatuses WHERE [Name] = 'MigrationConfirmed')
	INSERT INTO FiberServiceActivationAppointmentStatuses(FiberServiceActivationAppointmentStatusId, [Name], IsConfirmed)
	VALUES (4, 'MigrationConfirmed', 1)

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationAppointmentStatuses WHERE [Name] = 'MigrationAutoConfirmed')
	INSERT INTO FiberServiceActivationAppointmentStatuses(FiberServiceActivationAppointmentStatusId, [Name], IsConfirmed)
	VALUES (5, 'MigrationAutoConfirmed', 1)