USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceModuleStatus')
    DROP PROCEDURE [dbo].SetFiberServiceVoiceModuleStatus
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceModuleStatus
	@FiberServiceVoiceModuleId INT,
	@ServiceCustomerDocumentFileStatusId INT,
	@RejectionReason VARCHAR(2000)
AS
BEGIN

    SET NOCOUNT ON

	DECLARE @FileId INT
	SELECT @FileId = ServiceCustomerDocumentFileId
		FROM FiberServiceVoiceModules
		WHERE FiberServiceVoiceModuleId = @FiberServiceVoiceModuleId

	UPDATE ServiceCustomerDocumentFiles
		SET ServiceCustomerDocumentFileStatusId = @ServiceCustomerDocumentFileStatusId
		WHERE ServiceCustomerDocumentFileId = @FileId

	UPDATE FiberServiceVoiceModules
		SET RejectionReason = @RejectionReason
		WHERE FiberServiceVoiceModuleId = @FiberServiceVoiceModuleId

END
GO
