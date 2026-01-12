USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceProviders')
BEGIN

	CREATE TABLE FiberServiceProviders(
		FiberServiceProviderId INT NOT NULL,
		Code VARCHAR(20) NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_FiberServiceProviders] PRIMARY KEY CLUSTERED (FiberServiceProviderId ASC))

END


IF NOT EXISTS (SELECT 1 FROM FiberServiceProviders WHERE Code = 'OF')
	INSERT INTO FiberServiceProviders(FiberServiceProviderId, Code, [Name])
	VALUES (1, 'OF', 'Open Fiber')

IF NOT EXISTS (SELECT 1 FROM FiberServiceProviders WHERE Code = 'FW')
	INSERT INTO FiberServiceProviders(FiberServiceProviderId, Code, [Name])
	VALUES (2, 'FW', 'Fastweb')