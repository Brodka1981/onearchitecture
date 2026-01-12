USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceMessageNetUserId')
	DROP PROCEDURE [dbo].SetFiberServiceVoiceMessageNetUserId
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceMessageNetUserId
	@ServiceId INT,
	@MessageNetUserId VARCHAR(20),
	@MessageNetUri VARCHAR(20)
AS
BEGIN

	SET NOCOUNT ON

	UPDATE fsv
		SET MessageNetUserId = @MessageNetUserId, MessageNetUri = @MessageNetUri
		FROM FiberServices fs
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		WHERE ServiceId = @ServiceId

END
GO
