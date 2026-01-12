USE [ArubaDelivery]
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ContactFirstName')
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN ContactFirstName NVARCHAR(150) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ContactLastName')
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN ContactLastName NVARCHAR(150) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ContactPhoneNumber')
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN ContactPhoneNumber VARCHAR(50) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ContactPhoneCountryCode')
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN ContactPhoneCountryCode VARCHAR(4) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiberServiceActivationTypeId')
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN FiberServiceActivationTypeId INT NOT NULL
END


-- FiberServiceProfiles

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FiberServiceTypeId')
BEGIN
	ALTER TABLE FiberServiceProfiles ALTER COLUMN FiberServiceTypeId INT NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'AreaCode')
BEGIN
	ALTER TABLE FiberServiceProfiles ALTER COLUMN AreaCode VARCHAR(50) NOT NULL	
END