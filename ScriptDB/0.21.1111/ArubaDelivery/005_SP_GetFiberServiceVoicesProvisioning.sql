USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoicesProvisioning')
    DROP PROCEDURE [dbo].[GetFiberServiceVoicesProvisioning]
GO


CREATE PROCEDURE [dbo].[GetFiberServiceVoicesProvisioning]

AS
BEGIN

	SELECT fs.ServiceId, fsas.DeactivationScheduledOnUtc, fsas.ServiceStatusId
	FROM FiberServices fs
	JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
	JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
	WHERE 
			(fsas.ServiceStatusId = 1) -- Activating
		OR (fsas.ServiceStatusId = 22 AND fsas.DeactivationScheduledOnUtc <= GETUTCDATE()) -- To be deactivate

END