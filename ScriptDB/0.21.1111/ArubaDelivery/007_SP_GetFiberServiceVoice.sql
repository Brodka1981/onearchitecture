USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetFiberServiceVoice]    Script Date: 04/04/2022 09:49:53 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoice')
    DROP PROCEDURE [dbo].[GetFiberServiceVoice]
GO


CREATE PROCEDURE [dbo].[GetFiberServiceVoice]
	@ServiceId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	
	SELECT		voice.FiberServiceAdditionalServiceId, 
				voice.PhoneNumber, 
				voice.MessageNetUserId,
				voice.MessageNetUri,
				addservice.ServiceStatusID,
				voice.MigrationCode,
				voice.FiberServiceVoiceActivationTypeId,
				voice.RequestedFrom
	FROM		FiberServices fiberservice
	INNER JOIN	FiberServiceAdditionalServices addservice
	ON			(addservice.FiberServiceAdditionalServiceId = fiberservice.VoiceAdditionalServiceId)	
	INNER JOIN 	FiberServiceVoices voice
	ON			(voice.FiberServiceAdditionalServiceId = addservice.FiberServiceAdditionalServiceId)
	WHERE		fiberservice.ServiceId = @ServiceId
				
END
