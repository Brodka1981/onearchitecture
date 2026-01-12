USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAppointmentSurveySent')
    DROP PROCEDURE [dbo].[SetFiberServiceAppointmentSurveySent]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAppointmentSurveySent]
    @SurveyId INT,
	@SendOnUtc DATETIME
AS
BEGIN

UPDATE FiberServiceAppointmentSurveys
    SET SurveySentOnUtc = @SendOnUtc
    WHERE SurveyId = @SurveyId

END