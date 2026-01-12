USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceModuleReplaced')
    DROP PROCEDURE [dbo].SetFiberServiceVoiceModuleReplaced
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceModuleReplaced
	@ServiceId INT
AS
BEGIN

    SET NOCOUNT ON

	UPDATE fsvm
		SET IsReplaced = 1
		FROM FiberServices fs
		JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fsas.FiberServiceAdditionalServiceId
		JOIN FiberServiceVoiceModules fsvm ON fsvm.FiberServiceVoiceId = fsv.FiberServiceAdditionalServiceId
		JOIN ServiceCustomerDocumentFiles scdf ON scdf.ServiceCustomerDocumentFileId = fsvm.ServiceCustomerDocumentFileId
		WHERE fs.ServiceID = @ServiceId AND scdf.ServiceCustomerDocumentFileStatusId = 5 -- Invalid

END
GO
