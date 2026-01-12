USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationRequested')
    DROP PROCEDURE [dbo].[SetFiberServiceActivationRequested]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivationRequested]
(
    @ServiceId INT,
    @ActivationRequestedOnUtc DATETIME
)
AS
BEGIN

	UPDATE FiberServices
	SET ActivationRequestedOnUtc = @ActivationRequestedOnUtc
	WHERE ServiceId = @ServiceId

END