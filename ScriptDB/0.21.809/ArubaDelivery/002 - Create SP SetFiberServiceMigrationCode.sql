USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigrationCode')
    DROP PROCEDURE [dbo].[SetFiberServiceMigrationCode]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigrationCode]
(
    @ServiceId INT,
    @MigrationCode VARCHAR(50)
)
AS
BEGIN

	UPDATE FiberServices
	SET MigrationCode = @MigrationCode
	WHERE ServiceId = @ServiceId
 
END