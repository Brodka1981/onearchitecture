USE [ArubaDelivery]
GO

-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FiberServiceConnectionTypeId')
BEGIN
	ALTER TABLE FiberServices ADD FiberServiceConnectionTypeId INT NULL -- CHANGE TO NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivationEgonAddressNumberId')
BEGIN
	ALTER TABLE FiberServices ADD ActivationEgonAddressNumberId BIGINT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FWe2eId')
BEGIN
	ALTER TABLE FiberServices ADD FWe2eId VARCHAR(50) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_FiberServiceConnectionTypes')
BEGIN
	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceConnectionTypes FOREIGN KEY(FiberServiceConnectionTypeId)
	REFERENCES FiberServiceConnectionTypes(FiberServiceConnectionTypeId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceConnectionTypes
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IX_FiberServices_OFResourceId_CosCode')
BEGIN
	CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServices_OFResourceId_CosCode ON FiberServices(OFResourceId, CosCode) WHERE OFResourceId IS NOT NULL AND CosCode IS NOT NULL
END


-- FiberServiceProfiles

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FiberServiceConnectionTypeId')
BEGIN
	ALTER TABLE FiberServiceProfiles ADD FiberServiceConnectionTypeId INT NULL -- CHANGE TO NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'FK_FiberServiceProfiles_FiberServiceConnectionTypes')
BEGIN
	ALTER TABLE FiberServiceProfiles WITH CHECK ADD CONSTRAINT FK_FiberServiceProfiles_FiberServiceConnectionTypes FOREIGN KEY(FiberServiceConnectionTypeId)
	REFERENCES FiberServiceConnectionTypes(FiberServiceConnectionTypeId)

	ALTER TABLE FiberServiceProfiles CHECK CONSTRAINT FK_FiberServiceProfiles_FiberServiceConnectionTypes
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'UserVlan')
BEGIN
	ALTER TABLE FiberServiceProfiles ADD UserVlan INT NULL -- CHANGE TO NOT NULL
END


-- FiberServicePops

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServicePops') AND [name] = 'ProvinceCode')
BEGIN
	ALTER TABLE FiberServicePops ADD ProvinceCode NVARCHAR(2) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServicePops') AND [name] = 'FiberServiceConnectionTypeId')
BEGIN
	ALTER TABLE FiberServicePops ADD FiberServiceConnectionTypeId INT NULL -- CHANGE TO NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServicePops') AND [name] = 'FK_FiberServicePops_FiberServiceConnectionTypes')
BEGIN
	ALTER TABLE FiberServicePops WITH CHECK ADD CONSTRAINT FK_FiberServicePops_FiberServiceConnectionTypes FOREIGN KEY(FiberServiceConnectionTypeId)
	REFERENCES FiberServiceConnectionTypes(FiberServiceConnectionTypeId)

	ALTER TABLE FiberServicePops CHECK CONSTRAINT FK_FiberServicePops_FiberServiceConnectionTypes
END


-- FiberServiceKits

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceKits') AND [name] = 'Port')
BEGIN
	ALTER TABLE FiberServiceKits ADD Port VARCHAR(10) NULL
END