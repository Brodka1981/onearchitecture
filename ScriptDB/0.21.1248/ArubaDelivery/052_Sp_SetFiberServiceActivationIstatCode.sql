USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationIstatCode')
	DROP PROCEDURE [dbo].SetFiberServiceActivationIstatCode
GO

CREATE PROCEDURE [dbo].SetFiberServiceActivationIstatCode
	@ServiceId INT,
	@ActivationIstatCode VARCHAR(10)
AS
BEGIN

	SET NOCOUNT ON

	UPDATE fs
		SET ActivationIstatCode = @ActivationIstatCode
		FROM FiberServices fs
		WHERE ServiceId = @ServiceId

END
GO
