USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceAppointmentSurveys')
    DROP PROCEDURE [dbo].[GetFiberServiceAppointmentSurveys]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceAppointmentSurveys]
    @IsSent BIT = NULL,
	@MaxAppointmentDay DATETIME = NULL
AS
BEGIN

SELECT
        SurveyId,
        FiberServiceId,
        AppointmentDate,
        SurveySentOnUtc
    FROM FiberServiceAppointmentSurveys
    WHERE (@IsSent IS NULL OR @IsSent = 0 AND SurveySentOnUtc IS NULL OR @IsSent = 1 AND SurveySentOnUtc IS NOT NULL)
	AND (@MaxAppointmentDay IS NULL OR CAST(AppointmentDate AS DATE) <= CAST(@MaxAppointmentDay AS DATE))
END