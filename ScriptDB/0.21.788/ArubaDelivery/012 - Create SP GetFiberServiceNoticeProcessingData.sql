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
		ActivatingMigrationId
	FROM FiberServices
	WHERE ServiceId = @ServiceId

END