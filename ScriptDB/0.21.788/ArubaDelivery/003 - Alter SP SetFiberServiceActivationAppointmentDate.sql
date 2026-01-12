USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationAppointmentDate')
    DROP PROCEDURE [dbo].[SetFiberServiceActivationAppointmentDate]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivationAppointmentDate]
(
	@ServiceId INT,
	@Date DATETIME,
    @StatusId INT
)
AS
BEGIN

	UPDATE FiberServices
	SET ActivationAppointmentDate = @Date, 
		FiberServiceActivationAppointmentStatusId = @StatusId
	WHERE ServiceId = @ServiceId

END