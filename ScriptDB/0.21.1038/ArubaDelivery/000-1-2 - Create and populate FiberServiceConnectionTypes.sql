USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceConnectionTypes')
BEGIN

	CREATE TABLE FiberServiceConnectionTypes(
		FiberServiceConnectionTypeId INT NOT NULL,
		Code VARCHAR(20) NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
		FiberServiceProviderId INT NOT NULL
	CONSTRAINT [PK_FiberServiceConnectionTypes] PRIMARY KEY CLUSTERED (FiberServiceConnectionTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceConnectionTypes') AND [name] = 'FK_FiberServiceConnectionTypes_FiberServiceProviders')
BEGIN
	ALTER TABLE FiberServiceConnectionTypes WITH CHECK ADD CONSTRAINT FK_FiberServiceConnectionTypes_FiberServiceProviders FOREIGN KEY(FiberServiceProviderId)
	REFERENCES FiberServiceProviders(FiberServiceProviderId)

	ALTER TABLE FiberServiceConnectionTypes CHECK CONSTRAINT FK_FiberServiceConnectionTypes_FiberServiceProviders
END


IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypes WHERE Code = 'OF_FTTH')
	INSERT INTO FiberServiceConnectionTypes(FiberServiceConnectionTypeId, Code, [Name], FiberServiceProviderId)
	VALUES (1, 'OF_FTTH', 'Open Fiber FTTH', (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'OF'))

IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_GPON')
	INSERT INTO FiberServiceConnectionTypes(FiberServiceConnectionTypeId, Code, [Name], FiberServiceProviderId)
	VALUES (2, 'FW_FTTH_GPON', 'Fastweb FTTH GPON', (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'FW'))

IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypes WHERE Code = 'FW_FTTH_VULA_TI')
	INSERT INTO FiberServiceConnectionTypes(FiberServiceConnectionTypeId, Code, [Name], FiberServiceProviderId)
	VALUES (3, 'FW_FTTH_VULA_TI', 'Fastweb FTTH VULA TI', (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'FW'))