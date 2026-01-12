USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceProvisioningLockFree')
	DROP PROCEDURE [dbo].[SetFiberServiceProvisioningLockFree]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceProvisioningLockFree]
(	
	@FiberServiceId INT,
	@ProvisioningLockId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET IsProvisioningLockSet = 0, ProvisioningLockExpiresOnUtc = NULL
    WHERE ServiceId = @FiberServiceId AND ProvisioningLockId = @ProvisioningLockId

END