USE [ArubaDelivery]
GO

SET XACT_ABORT ON

DECLARE @ForceFullExecution BIT = 1

BEGIN TRANSACTION

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'Pop' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN Pop VARCHAR(100) NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'Kit' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN Kit VARCHAR(100) NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiberServiceConnectionTypeId' AND (@ForceFullExecution = 1 OR is_nullable = 1))
BEGIN
	ALTER TABLE FiberServices ALTER COLUMN FiberServiceConnectionTypeId INT NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_FWe2eId')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_FWe2eId ON FiberServices(FWe2eId) WHERE FWe2eId IS NOT NULL;
END


-- FiberServicePops

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServicePops') AND [name] = 'FiberServiceConnectionTypeId' AND (@ForceFullExecution = 1 OR is_nullable = 1))
BEGIN
	ALTER TABLE FiberServicePops ALTER COLUMN FiberServiceConnectionTypeId INT NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServicePops') AND [name] = 'Pop' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN

	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceKits_FiberServicePops')
	BEGIN
		ALTER TABLE FiberServiceKits DROP CONSTRAINT FK_FiberServiceKits_FiberServicePops
	END

	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceSvlans_FiberServicePops')
	BEGIN
		ALTER TABLE FiberServiceSvlans DROP CONSTRAINT FK_FiberServiceSvlans_FiberServicePops
	END

	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServicePops')
	BEGIN
		ALTER TABLE FiberServiceCvlans DROP CONSTRAINT FK_FiberServiceCvlans_FiberServicePops
	END


	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceSvlans_FiberServiceKits')
	BEGIN
		ALTER TABLE FiberServiceSvlans DROP CONSTRAINT FK_FiberServiceSvlans_FiberServiceKits
	END

	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServiceKits')
	BEGIN
		ALTER TABLE FiberServiceCvlans DROP CONSTRAINT FK_FiberServiceCvlans_FiberServiceKits
	END


	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServiceSvlans')
	BEGIN
		ALTER TABLE FiberServiceCvlans DROP CONSTRAINT FK_FiberServiceCvlans_FiberServiceSvlans
	END

	ALTER TABLE FiberServicePops ALTER COLUMN Pop VARCHAR(100) NOT NULL
END


-- FiberServiceKits

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceKits') AND [name] = 'Pop' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServiceKits ALTER COLUMN Pop VARCHAR(100) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceKits') AND [name] = 'Kit' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceSvlans_FiberServiceKits')
	BEGIN
		ALTER TABLE FiberServiceSvlans DROP CONSTRAINT FK_FiberServiceSvlans_FiberServiceKits
	END

	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServiceKits')
	BEGIN
		ALTER TABLE FiberServiceCvlans DROP CONSTRAINT FK_FiberServiceCvlans_FiberServiceKits
	END


	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServiceSvlans')
	BEGIN
		ALTER TABLE FiberServiceCvlans DROP CONSTRAINT FK_FiberServiceCvlans_FiberServiceSvlans
	END

	ALTER TABLE FiberServiceKits ALTER COLUMN Kit VARCHAR(100) NOT NULL
END


-- FiberServiceSvlans

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceSvlans') AND [name] = 'Pop' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN

	IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServiceSvlans')
	BEGIN
		ALTER TABLE FiberServiceCvlans DROP CONSTRAINT FK_FiberServiceCvlans_FiberServiceSvlans
	END

	ALTER TABLE FiberServiceSvlans ALTER COLUMN Pop VARCHAR(100) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceSvlans') AND [name] = 'Kit' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServiceSvlans ALTER COLUMN Kit VARCHAR(100) NOT NULL
END


-- FiberServiceCvlans

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceCvlans') AND [name] = 'Pop' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServiceCvlans ALTER COLUMN Pop VARCHAR(100) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceCvlans') AND [name] = 'Kit' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServiceCvlans ALTER COLUMN Kit VARCHAR(100) NOT NULL
END


-- FiberServiceProfiles

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FiberServiceConnectionTypeId' AND (@ForceFullExecution = 1 OR is_nullable = 1))
BEGIN
	ALTER TABLE FiberServiceProfiles ALTER COLUMN FiberServiceConnectionTypeId INT NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'UserVlan' AND (@ForceFullExecution = 1 OR is_nullable = 1))
BEGIN
	ALTER TABLE FiberServiceProfiles ALTER COLUMN UserVlan INT NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'OFProfile' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServiceProfiles ALTER COLUMN OFProfile VARCHAR(100) NOT NULL
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'RadiusProfile' AND (@ForceFullExecution = 1 OR max_length <> 100))
BEGIN
	ALTER TABLE FiberServiceProfiles ALTER COLUMN RadiusProfile VARCHAR(100) NOT NULL
END


-------------------
-- RE-ADD CONSTRAINT

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceKits_FiberServicePops')
BEGIN
	ALTER TABLE FiberServiceKits WITH NOCHECK ADD CONSTRAINT FK_FiberServiceKits_FiberServicePops FOREIGN KEY(Pop)
	REFERENCES FiberServicePops (Pop)

	 ALTER TABLE FiberServiceKits CHECK CONSTRAINT FK_FiberServiceKits_FiberServicePops
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceSvlans_FiberServicePops')
BEGIN
	ALTER TABLE FiberServiceSvlans WITH NOCHECK ADD CONSTRAINT FK_FiberServiceSvlans_FiberServicePops FOREIGN KEY(Pop)
	REFERENCES FiberServicePops (Pop)

	 ALTER TABLE FiberServiceSvlans CHECK CONSTRAINT FK_FiberServiceSvlans_FiberServicePops
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceSvlans_FiberServiceKits')
BEGIN
	ALTER TABLE FiberServiceSvlans WITH NOCHECK ADD CONSTRAINT FK_FiberServiceSvlans_FiberServiceKits FOREIGN KEY(Pop, Kit)
	REFERENCES FiberServiceKits (Pop, Kit)

	 ALTER TABLE FiberServiceSvlans CHECK CONSTRAINT FK_FiberServiceSvlans_FiberServiceKits
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServicePops')
BEGIN
	ALTER TABLE FiberServiceCvlans WITH NOCHECK ADD CONSTRAINT FK_FiberServiceCvlans_FiberServicePops FOREIGN KEY(Pop)
	REFERENCES FiberServicePops (Pop)

	 ALTER TABLE FiberServiceCvlans CHECK CONSTRAINT FK_FiberServiceCvlans_FiberServicePops
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServiceKits')
BEGIN
	ALTER TABLE FiberServiceCvlans WITH NOCHECK ADD CONSTRAINT FK_FiberServiceCvlans_FiberServiceKits FOREIGN KEY(Pop, Kit)
	REFERENCES FiberServiceKits (Pop, Kit)

	 ALTER TABLE FiberServiceCvlans CHECK CONSTRAINT FK_FiberServiceCvlans_FiberServiceKits
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME = 'FK_FiberServiceCvlans_FiberServiceSvlans')
BEGIN
	ALTER TABLE FiberServiceCvlans WITH NOCHECK ADD CONSTRAINT FK_FiberServiceCvlans_FiberServiceSvlans FOREIGN KEY(Pop, Kit, Svlan)
	REFERENCES FiberServiceSvlans (Pop, Kit, Svlan)

	 ALTER TABLE FiberServiceCvlans CHECK CONSTRAINT FK_FiberServiceCvlans_FiberServiceSvlans
END

COMMIT