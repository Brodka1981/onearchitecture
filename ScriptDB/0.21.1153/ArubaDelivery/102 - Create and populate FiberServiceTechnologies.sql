USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceTechnologies')
BEGIN

	CREATE TABLE FiberServiceTechnologies (
		FiberServiceTechnologyId INT NOT NULL,
		Code VARCHAR(20) NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_FiberServiceTechnologies] PRIMARY KEY CLUSTERED (FiberServiceTechnologyId ASC))

END



IF NOT EXISTS (SELECT 1 FROM FiberServiceTechnologies WHERE Code = 'FTTH')
	INSERT INTO FiberServiceTechnologies(FiberServiceTechnologyId, Code, [Name])
	VALUES (1, 'FTTH', 'Fiber To The Home')

IF NOT EXISTS (SELECT 1 FROM FiberServiceTechnologies WHERE Code = 'FTTC')
	INSERT INTO FiberServiceTechnologies(FiberServiceTechnologyId, Code, [Name])
	VALUES (2, 'FTTC', 'Fiber To The Cabinet')
