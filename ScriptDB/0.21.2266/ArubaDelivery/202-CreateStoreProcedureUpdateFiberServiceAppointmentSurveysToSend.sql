USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceAppointmentSurveysToSend')
    DROP PROCEDURE [dbo].[UpdateFiberServiceAppointmentSurveysToSend]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceAppointmentSurveysToSend]
    @MinDacDate DATETIME,
	@MaxDacDate DATETIME
AS
BEGIN

INSERT INTO FiberServiceAppointmentSurveys(FiberServiceId, AppointmentDate)
    SELECT 
        FS.ServiceId,
        FS.ActivationAppointmentDate
    FROM FiberServices FS
    JOIN FiberServiceActivationAppointmentStatuses AAS ON AAS.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
    LEFT JOIN FiberServiceAppointmentSurveys FSAS ON FSAS.FiberServiceId = FS.ServiceId AND FSAS.AppointmentDate = FS.ActivationAppointmentDate
    WHERE AAS.IsConfirmed = 1
		AND FS.ActivationAppointmentDate >= @MinDacDate AND FS.ActivationAppointmentDate <= @MaxDacDate
        AND FSAS.AppointmentDate IS NULL

END