USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceAdditionalServiceTypes')
BEGIN

	CREATE TABLE FiberServiceAdditionalServiceTypes(
		FiberServiceAdditionalServiceTypeId INT NOT NULL,
		[Description] NVARCHAR(50) NOT NULL,
		ProductCode NVARCHAR(50) NULL
	CONSTRAINT [PK_FiberServiceAdditionalServiceTypes] PRIMARY KEY CLUSTERED (FiberServiceAdditionalServiceTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE [Description] = 'Static IPv6 address')
	INSERT INTO FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId, [Description], ProductCode)
	VALUES (1, 'Static IPv6 address', NULL)

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE [Description] = 'Static IPv4 address')
	INSERT INTO FiberServiceAdditionalServiceTypes(FiberServiceAdditionalServiceTypeId, [Description], ProductCode)
	VALUES (2, 'Static IPv4 address', 'FIBER_ADDON_STATICIPV4')
