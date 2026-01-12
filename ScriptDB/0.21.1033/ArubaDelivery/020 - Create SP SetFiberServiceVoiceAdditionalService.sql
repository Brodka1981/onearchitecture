USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceAdditionalService')
    DROP PROCEDURE [dbo].[SetFiberServiceVoiceAdditionalService]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceVoiceAdditionalService]
(
    @FiberServiceId INT,
	@AdditionalServiceId INT
)
AS
BEGIN

    UPDATE FiberServices
	SET VoiceAdditionalServiceId = @AdditionalServiceId
	WHERE ServiceId = @FiberServiceId

END
