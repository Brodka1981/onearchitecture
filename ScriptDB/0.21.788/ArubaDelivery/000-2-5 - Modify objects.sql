USE [ArubaDelivery]
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiberServiceActivationAppointmentStatusId')
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN FiberServiceActivationAppointmentStatusId INT NOT NULL
END


-- FiberServiceMigrations

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceMigrations') AND [name] = 'IsProvisioningLockSet')
BEGIN
	ALTER TABLE FiberServiceMigrations ALTER COLUMN IsProvisioningLockSet BIT NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceMigrations') AND [name] = 'ProvisioningLockId')
BEGIN
	ALTER TABLE FiberServiceMigrations ALTER COLUMN ProvisioningLockId INT NOT NULL
END


-- FiberServiceWorkOrders

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceWorkOrders') AND [name] = 'FiberServiceId')
BEGIN
	ALTER TABLE FiberServiceWorkOrders ALTER COLUMN FiberServiceId INT NULL
END

-- FiberServiceOperations

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceOperations') AND [name] = 'RequestReasonCode')
BEGIN
	ALTER TABLE FiberServiceOperations ALTER COLUMN RequestReasonCode VARCHAR(50) NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceOperations') AND [name] = 'ResponseReasonCode')
BEGIN
	ALTER TABLE FiberServiceOperations ALTER COLUMN ResponseReasonCode VARCHAR(50) NULL
END

-- FiberServiceActivationTypes

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceActivationTypes') AND [name] = 'IsNewDelivery')
BEGIN
	ALTER TABLE FiberServiceActivationTypes ALTER COLUMN IsNewDelivery BIT NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceActivationTypes') AND [name] = 'IsMigration')
BEGIN
	ALTER TABLE FiberServiceActivationTypes ALTER COLUMN IsMigration BIT NOT NULL
END

-- FiberServiceEventTypes

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceEventTypes') AND [name] = 'IsExternalSource')
BEGIN
	ALTER TABLE FiberServiceEventTypes ALTER COLUMN IsExternalSource BIT NOT NULL
END

