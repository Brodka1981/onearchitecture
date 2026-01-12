USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

ALTER PROCEDURE [dbo].[GetFiberServiceVoice]
	@ServiceId INT,
	@MessageNetUserId VARCHAR(20) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT fsv.FiberServiceAdditionalServiceId,
			fs.ServiceID,
			fsv.PhoneNumber,
			fsv.MessageNetUserId,
			fsv.MessageNetUri,
			fsas.ServiceStatusID,
			fsv.MigrationCode,
			fsv.FiberServiceVoiceActivationTypeId,
			fsv.RequestedFrom,
			fsv.FiberServiceVoiceProfileId,
			fsv.FiberServiceVoiceProvisioningStatusId,
			fsv.NumberPortabilityId,
			fsv.CustomerDocumentId AS ServiceCustomerDocumentId,
			fsv.AssignedPhoneNumber
		FROM FiberServices fs
		INNER JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		INNER JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fsas.FiberServiceAdditionalServiceId
		WHERE 1=1
			AND (@ServiceId IS NULL OR fs.ServiceId = @ServiceId)
			AND (@MessageNetUserId IS NULL OR fsv.MessageNetUserId = @MessageNetUserId)
END
GO
