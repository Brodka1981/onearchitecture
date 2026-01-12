USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationOrderConfirmed')
    DROP PROCEDURE [dbo].[SetFiberServiceActivationOrderConfirmed]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivationOrderConfirmed]
(
    @ServiceId INT,
    @ActivationOrderConfirmedOnUtc DATETIME
)
AS
BEGIN

	UPDATE FiberServices
	SET ActivationOrderConfirmedOnUtc = @ActivationOrderConfirmedOnUtc
	WHERE ServiceId = @ServiceId

END