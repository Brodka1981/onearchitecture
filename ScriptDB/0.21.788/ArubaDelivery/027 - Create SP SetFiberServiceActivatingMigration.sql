USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivatingMigration')
    DROP PROCEDURE [dbo].[SetFiberServiceActivatingMigration]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivatingMigration]
(
    @ServiceId INT,
    @ActivatingMigrationId INT
)
AS
BEGIN

	UPDATE FiberServices
	SET ActivatingMigrationId = @ActivatingMigrationId
	WHERE ServiceId = @ServiceId

END