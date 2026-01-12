USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceDeactivation')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceDeactivation]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceDeactivation]
(
    @AdditionalServiceId INT,
	@ServiceStatusId INT,
	@DeactivatedOnUtc DATETIME,
	@DeactivationScheduledOnUtc DATETIME,
	@PendingWorkOrderId INT
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
	SET ServiceStatusId = @ServiceStatusId,
		DeactivatedOnUtc = @DeactivatedOnUtc,
		DeactivationScheduledOnUtc = @DeactivationScheduledOnUtc,
		PendingWorkOrderId = @PendingWorkOrderId
	WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END
