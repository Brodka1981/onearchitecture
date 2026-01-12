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
        FS.ServiceId,
        FS.ActivationAppointmentDate,
		FS.FiberServiceType AS FiberServiceTypeId,
        FS.FiberServiceActivationTypeId AS ActivationTypeId,
		FS.ActivatingMigrationId,
		FSV.FiberServiceVoiceActivationTypeId
	FROM FiberServices FS
	LEFT JOIN FiberServiceVoices FSV ON FSV.FiberServiceAdditionalServiceId = FS.VoiceAdditionalServiceId
	WHERE FS.ServiceId = @ServiceId

END