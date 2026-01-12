USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigrationProvisioningLockFree')
	DROP PROCEDURE [dbo].[SetFiberServiceMigrationProvisioningLockFree]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigrationProvisioningLockFree]
(	
	@MigrationId INT,
	@ProvisioningLockId INT
)
AS
BEGIN

    UPDATE FiberServiceMigrations
    SET IsProvisioningLockSet = 0, ProvisioningLockExpiresOnUtc = NULL
    WHERE FiberServiceMigrationId = @MigrationId AND ProvisioningLockId = @ProvisioningLockId

END