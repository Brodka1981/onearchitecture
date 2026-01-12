USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigratedOut')
    DROP PROCEDURE [dbo].[SetFiberServiceMigratedOut]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigratedOut]
(
    @ServiceId INT,
    @DeactivatingMigrationId INT,
    @MigratedOutOnUtc DATETIME
)
AS
BEGIN

	UPDATE FiberServices
	SET DeactivatingMigrationId = @DeactivatingMigrationId, MigratedOutOnUtc = @MigratedOutOnUtc
	WHERE ServiceId = @ServiceId

END