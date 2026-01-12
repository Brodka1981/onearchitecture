USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceWorkOrderTypes] WHERE Name = 'MigrationKit')
	INSERT INTO FiberServiceWorkOrderTypes (FiberServiceWorkOrderTypeId, Name) VALUES (15, 'MigrationKit')
