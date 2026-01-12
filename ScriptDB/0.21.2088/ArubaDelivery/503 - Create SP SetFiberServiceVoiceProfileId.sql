USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceProfileId')
    DROP PROCEDURE [dbo].[SetFiberServiceVoiceProfileId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceVoiceProfileId]
(
    @AdditionalServiceId INT,
    @VoiceProfileId INT
)
AS
BEGIN

    UPDATE FiberServiceVoices
    SET FiberServiceVoiceProfileId = @VoiceProfileId
    WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END