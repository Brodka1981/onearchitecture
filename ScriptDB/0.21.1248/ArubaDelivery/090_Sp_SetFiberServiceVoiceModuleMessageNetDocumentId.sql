USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceModuleMessageNetDocumentId')
    DROP PROCEDURE [dbo].SetFiberServiceVoiceModuleMessageNetDocumentId
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceModuleMessageNetDocumentId
	@FiberServiceVoiceModuleId INT,
	@MessageNetDocumentId VARCHAR(20)
AS
BEGIN

    SET NOCOUNT ON

	UPDATE FiberServiceVoiceModules
		SET MessageNetDocumentId = @MessageNetDocumentId
		WHERE FiberServiceVoiceModuleId = @FiberServiceVoiceModuleId

END
GO
