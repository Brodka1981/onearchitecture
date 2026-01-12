USE [ArubaDelivery]
GO

-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiberServiceActivationAppointmentStatusId')
BEGIN
	ALTER TABLE FiberServices ADD FiberServiceActivationAppointmentStatusId INT NULL

	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceActivationAppointmentStatuses FOREIGN KEY(FiberServiceActivationAppointmentStatusId)
	REFERENCES FiberServiceActivationAppointmentStatuses(FiberServiceActivationAppointmentStatusId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceActivationAppointmentStatuses
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'MigratedOutOnUtc')
BEGIN
	ALTER TABLE FiberServices ADD MigratedOutOnUtc DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivatingMigrationId')
BEGIN
	ALTER TABLE FiberServices ADD ActivatingMigrationId INT NULL

	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_ActivatingFiberServiceMigrations FOREIGN KEY(ActivatingMigrationId)
	REFERENCES FiberServiceMigrations(FiberServiceMigrationId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_ActivatingFiberServiceMigrations
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'DeactivatingMigrationId')
BEGIN
	ALTER TABLE FiberServices ADD DeactivatingMigrationId INT NULL

	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_DeactivatingFiberServiceMigrations FOREIGN KEY(DeactivatingMigrationId)
	REFERENCES FiberServiceMigrations(FiberServiceMigrationId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_DeactivatingFiberServiceMigrations
END

-- FiberServiceMigrations

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceMigrations') AND [name] = 'IX_FiberServiceMigrations_FiberServiceMigrationTypeId_RequestOrderCode')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceMigrations_FiberServiceMigrationTypeId_RequestOrderCode ON FiberServiceMigrations(FiberServiceMigrationTypeId, RequestOrderCode) WHERE RequestOrderCode IS NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceMigrations') AND [name] = 'IsProvisioningLockSet')
BEGIN
	ALTER TABLE FiberServiceMigrations ADD IsProvisioningLockSet BIT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceMigrations') AND [name] = 'ProvisioningLockId')
BEGIN
	ALTER TABLE FiberServiceMigrations ADD ProvisioningLockId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceMigrations') AND [name] = 'ProvisioningLockExpiresOnUtc')
BEGIN
	ALTER TABLE FiberServiceMigrations ADD ProvisioningLockExpiresOnUtc DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceMigrations') AND [name] = 'RetriedMigrationId')
BEGIN
	ALTER TABLE FiberServiceMigrations ADD RetriedMigrationId INT NULL

	ALTER TABLE FiberServiceMigrations WITH CHECK ADD CONSTRAINT FK_FiberServiceMigrations_FiberServiceRetriedMigrations FOREIGN KEY(RetriedMigrationId)
	REFERENCES FiberServiceMigrations(FiberServiceMigrationId)

	ALTER TABLE FiberServiceMigrations CHECK CONSTRAINT FK_FiberServiceMigrations_FiberServiceRetriedMigrations
END

-- FiberServiceActivationTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceActivationTypes') AND [name] = 'IsNewDelivery')
BEGIN
	ALTER TABLE FiberServiceActivationTypes ADD IsNewDelivery BIT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceActivationTypes') AND [name] = 'IsMigration')
BEGIN
	ALTER TABLE FiberServiceActivationTypes ADD IsMigration BIT NULL
END

-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceEventTypes') AND [name] = 'IsExternalSource')
BEGIN
	ALTER TABLE FiberServiceEventTypes ADD IsExternalSource BIT NULL
END

