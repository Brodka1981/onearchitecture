USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceProvisioningLock')
	DROP PROCEDURE [dbo].[SetFiberServiceProvisioningLock]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceProvisioningLock]
(	
	@FiberServiceId INT,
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
    FROM FiberServices WITH(UPDLOCK, READPAST)
    WHERE ServiceId = @FiberServiceId AND (IsProvisioningLockSet = 0 OR ProvisioningLockExpiresOnUtc <= GETUTCDATE())

    IF @ProvisioningLockAcquired = 1
    BEGIN
        SET @NewProvisioningLockId = @ProvisioningLockId + 1

        UPDATE FiberServices
        SET IsProvisioningLockSet = 1, ProvisioningLockExpiresOnUtc = DATEADD(SECOND, @LockTimeoutSeconds, GETUTCDATE()), ProvisioningLockId = @NewProvisioningLockId
        WHERE ServiceId = @FiberServiceId 
    END

    COMMIT

END