USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceActivation')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceActivation]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceActivation]
(
    @AdditionalServiceId INT,
	@ServiceStatusId INT,
	@ActivatedOnUtc DATETIME,
	@PendingWorkOrderId INT
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
	SET ServiceStatusId = @ServiceStatusId,
		ActivatedOnUtc = @ActivatedOnUtc,
		PendingWorkOrderId = @PendingWorkOrderId
	WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END
