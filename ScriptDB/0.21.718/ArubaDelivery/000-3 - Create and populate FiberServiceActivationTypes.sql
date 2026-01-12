USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[FiberServiceRouterTypes]    Script Date: 13/10/2020 11.03.57 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceActivationTypes')
BEGIN

	CREATE TABLE FiberServiceActivationTypes(
		FiberServiceActivationTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
	CONSTRAINT [PK_FiberServiceActivationTypes] PRIMARY KEY (FiberServiceActivationTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationTypes WHERE [Name] = 'Unknown')
	INSERT INTO FiberServiceActivationTypes(FiberServiceActivationTypeId, [Name])
	VALUES (1, 'Unknown')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationTypes WHERE [Name] = 'ActivateNew')
	INSERT INTO FiberServiceActivationTypes(FiberServiceActivationTypeId, [Name])
	VALUES (2, 'ActivateNew')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationTypes WHERE [Name] = 'ActivateAnother')
	INSERT INTO FiberServiceActivationTypes(FiberServiceActivationTypeId, [Name])
	VALUES (3, 'ActivateAnother')

IF NOT EXISTS (SELECT 1 FROM FiberServiceActivationTypes WHERE [Name] = 'Migration')
	INSERT INTO FiberServiceActivationTypes(FiberServiceActivationTypeId, [Name])
	VALUES (4, 'Migration')