USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceMigrationProvisioningLock')
	DROP PROCEDURE [dbo].[SetFiberServiceMigrationProvisioningLock]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceMigrationProvisioningLock]
(	
	@MigrationId INT,
	@LockTimeoutSeconds INT,
	@NewProvisioningLockId INT OUTPUT
)
AS
BEGIN

	DECLARE @ProvisioningLockId INT
	DECLARE @ProvisioningLockAcquired BIT = 0

	BEGIN TRANSACTION

    SELECT @ProvisioningLockAcquired = 1,
        @ProvisioningLockId = ProvisioningLockId
    FROM FiberServiceMigrations WITH(UPDLOCK, READPAST)
    WHERE FiberServiceMigrationId = @MigrationId AND (IsProvisioningLockSet = 0 OR ProvisioningLockExpiresOnUtc <= GETUTCDATE())

    IF @ProvisioningLockAcquired = 1
    BEGIN
        SET @NewProvisioningLockId = @ProvisioningLockId + 1

        UPDATE FiberServiceMigrations
        SET IsProvisioningLockSet = 1, ProvisioningLockExpiresOnUtc = DATEADD(SECOND, @LockTimeoutSeconds, GETUTCDATE()), ProvisioningLockId = @NewProvisioningLockId
        WHERE FiberServiceMigrationId = @MigrationId 
    END

    COMMIT

END