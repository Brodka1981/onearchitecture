USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingRadiusProvisionings')
	DROP PROCEDURE [dbo].[GetFiberServicePendingRadiusProvisionings]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingRadiusProvisionings]
AS
BEGIN

    SELECT FS.ServiceId,
		FSWO.FiberServiceWorkOrderId,
		FSWO.OrderCodeOLO,
		FSWO.OrderId,
		FSWO.FiberServiceWorkOrderStatusId,
		FS.OFResourceId,
		FSWO.OFServiceId
    FROM FiberServiceWorkOrders FSWO
	JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
	JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
    WHERE FSWO.OFServiceId IS NOT NULL
		AND ((FSWOS.[Name] IN ('ActivationAccepted', 'ActivationAcceptSuspended', 'ActivationCompleted', 'DeactivationStarted', 'DeactivationCompleted', 'DeactivationFailed') AND FSWO.IsRadiusProcessed = 0)
			OR (FSWOS.[Name] IN ('ActivationCancelled', 'ActivationCompleteFailed') AND FSWO.IsRadiusProcessed IS NOT NULL))
    ORDER BY ISNULL(FSWO.EndDateUtc, FSWO.UpdateDateUtc)

END