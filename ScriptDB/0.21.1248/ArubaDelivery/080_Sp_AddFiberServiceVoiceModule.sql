USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberServiceVoiceModule')
    DROP PROCEDURE [dbo].AddFiberServiceVoiceModule
GO

CREATE PROCEDURE [dbo].AddFiberServiceVoiceModule
	@ServiceId INT,
	@ServiceCustomerDocumentFileId INT
AS
BEGIN

    SET NOCOUNT ON

	DECLARE @FiberServiceAdditionalServiceId INT;
	SELECT @FiberServiceAdditionalServiceId = VoiceAdditionalServiceId
		FROM FiberServices
		WHERE ServiceId = @ServiceId

	INSERT INTO FiberServiceVoiceModules (FiberServiceVoiceId, ServiceCustomerDocumentFileId)
		VALUES (@FiberServiceAdditionalServiceId, @ServiceCustomerDocumentFileId)

	DECLARE @FiberServiceVoiceModuleId INT;
	SET @FiberServiceVoiceModuleId = SCOPE_IDENTITY()
	SELECT @FiberServiceVoiceModuleId AS FiberServiceVoiceModuleId

END
GO
