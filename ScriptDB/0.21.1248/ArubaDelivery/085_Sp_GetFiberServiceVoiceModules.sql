USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoiceModules')
    DROP PROCEDURE [dbo].GetFiberServiceVoiceModules
GO

CREATE PROCEDURE [dbo].GetFiberServiceVoiceModules
(
	@ServiceId INT,
	@MessageNetDocumentId VARCHAR(20),
	@ServiceCustomerDocumentFileId INT
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT fsvm.FiberServiceVoiceModuleId, scdf.ServiceCustomerDocumentFileId, scdf.ServiceCustomerDocumentFileTypeId,
			scdf.ServiceCustomerDocumentFileStatusId, fsvm.RejectionReason, fsvm.MessageNetDocumentId, fsvm.IsReplaced, scdf.SourceFileName, fsvm.CreatedOnUtc
		FROM FiberServices fs
		JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fsas.FiberServiceAdditionalServiceId
		JOIN FiberServiceVoiceModules fsvm ON fsvm.FiberServiceVoiceId = fsv.FiberServiceAdditionalServiceId
		JOIN ServiceCustomerDocumentFiles scdf ON scdf.ServiceCustomerDocumentFileId = fsvm.ServiceCustomerDocumentFileId
		JOIN ServiceCustomerDocuments scd ON scd.ServiceCustomerDocumentId = scdf.ServiceCustomerDocumentId
		WHERE 1 = 1
			AND (@ServiceId IS NULL OR fs.ServiceId = @ServiceId)
			AND (@MessageNetDocumentId IS NULL OR fsvm.MessageNetDocumentId = @MessageNetDocumentId)
			AND (@ServiceCustomerDocumentFileId IS NULL OR scdf.ServiceCustomerDocumentFileId = @ServiceCustomerDocumentFileId)
END
GO
