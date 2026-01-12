USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceNoticeProcessingData')
	DROP PROCEDURE [dbo].[GetFiberServiceNoticeProcessingData]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceNoticeProcessingData]
(
    @ServiceId INT
)
AS
BEGIN

    SELECT 
        ServiceId,
        ActivationAppointmentDate,
        FiberServiceActivationTypeId AS ActivationTypeId,
		ActivatingMigrationId,
		FSV.FiberServiceVoiceActivationTypeId
	FROM FiberServices FS
	LEFT JOIN FiberServiceVoices FSV ON FSV.FiberServiceAdditionalServiceId = FS.VoiceAdditionalServiceId
	WHERE ServiceId = @ServiceId

END