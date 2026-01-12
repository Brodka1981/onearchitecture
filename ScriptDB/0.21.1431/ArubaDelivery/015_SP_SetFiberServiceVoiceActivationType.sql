USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceActivationType')
	DROP PROCEDURE [dbo].SetFiberServiceVoiceActivationType
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceActivationType
	@ServiceId INT,
	@ActivationType INT
AS
BEGIN

	SET NOCOUNT ON

	UPDATE fsv
		SET FiberServiceVoiceActivationTypeId = @ActivationType
		FROM FiberServices fs
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		WHERE ServiceId = @ServiceId

END
GO
