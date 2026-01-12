USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceProvisioningStatus')
    DROP PROCEDURE [dbo].SetFiberServiceVoiceProvisioningStatus
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceProvisioningStatus
(
	@ServiceId INT,
	@FiberServiceVoiceProvisioningStatusId INT,
	@FiberServiceAdditionalStatusId INT
)
AS
BEGIN
	UPDATE fsv
		SET FiberServiceVoiceProvisioningStatusId = @FiberServiceVoiceProvisioningStatusId
		FROM FiberServices fs
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		WHERE fs.ServiceID = @ServiceId

	IF (@FiberServiceAdditionalStatusId IS NOT NULL)
	BEGIN
		UPDATE fsas
			SET ServiceStatusID = @FiberServiceAdditionalStatusId
			FROM FiberServices fs
			JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
			WHERE fs.ServiceID = @ServiceId
	END

END
GO
