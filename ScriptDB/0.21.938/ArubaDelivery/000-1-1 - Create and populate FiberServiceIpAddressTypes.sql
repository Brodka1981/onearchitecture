USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceIpAddressTypes')
BEGIN

	CREATE TABLE FiberServiceIpAddressTypes(
		FiberServiceIpAddressTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_FiberServiceIpAddressTypes] PRIMARY KEY CLUSTERED (FiberServiceIpAddressTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceIpAddressTypes WHERE [Name] = 'IPv4')
	INSERT INTO FiberServiceIpAddressTypes(FiberServiceIpAddressTypeId, [Name])
	VALUES (1, 'IPv4')

IF NOT EXISTS (SELECT 1 FROM FiberServiceIpAddressTypes WHERE [Name] = 'IPv6')
	INSERT INTO FiberServiceIpAddressTypes(FiberServiceIpAddressTypeId, [Name])
	VALUES (2, 'IPv6')