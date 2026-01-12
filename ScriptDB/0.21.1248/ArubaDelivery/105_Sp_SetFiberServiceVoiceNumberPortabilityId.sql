USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceNumberPortabilityId')
    DROP PROCEDURE [dbo].SetFiberServiceVoiceNumberPortabilityId
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceNumberPortabilityId
	@ServiceId INT,
	@NumberPortabilityId VARCHAR(20)
AS
BEGIN

    SET NOCOUNT ON

	UPDATE fsv
		SET NumberPortabilityId = @NumberPortabilityId
		FROM FiberServices fs
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		WHERE ServiceId = @ServiceId

END
GO
