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

	SELECT
		FS.ServiceId,
		FSWO.FiberServiceWorkOrderId,
		FSWO.OrderCodeOLO,
		FSWO.OrderId,
		FSWO.FiberServiceWorkOrderTypeId,
		FSWO.FiberServiceWorkOrderStatusId,
		FS.OFResourceId,
		FSWO.OFServiceId
	FROM FiberServiceWorkOrders FSWO
	JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
	JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
	JOIN FiberServiceWorkOrderTypes FSWOT ON FSWOT.FiberServiceWorkOrderTypeId = FSWO.FiberServiceWorkOrderTypeId
	LEFT JOIN FiberServiceAdditionalServices FSAS ON FSAS.PendingWorkOrderId = FSWO.FiberServiceWorkOrderId
	WHERE FSWO.OFServiceId IS NOT NULL
	AND
	(
		(FSWOS.[Name] IN ('ActivationAccepted', 'ActivationAcceptSuspended', 'ActivationCompleted', 'DeactivationStarted', 'DeactivationCompleted', 'DeactivationFailed') AND FSWO.IsRadiusProcessed = 0)
		OR
		(FSWOS.[Name] IN ('ActivationAcquireFailed', 'ActivationAcceptFailed', 'ActivationCancelled', 'ActivationCompleteFailed') AND FSWO.IsRadiusProcessed IS NOT NULL)
		OR
		(FSWOS.[Name] IN ('StaticIpv6ActivationNotStarted', 'StaticIpv6ActivationStarted', 'StaticIpv4ActivationNotStarted', 'StaticIpv4ActivationStarted') AND FSWO.IsRadiusProcessed = 0)
		OR
		(FSWOS.[Name] IN ('StaticIpv6DeactivationNotStarted', 'StaticIpv6DeactivationStarted', 'StaticIpv4DeactivationNotStarted', 'StaticIpv4DeactivationStarted') AND FSWO.IsRadiusProcessed = 0 AND (FSAS.DeactivationScheduledOnUtc IS NULL OR CAST(FSAS.DeactivationScheduledOnUtc AS DATE) <= CAST(GETDATE() AS DATE)))
		OR
		(FSWOS.[Name] IN ('CgnatActivationNotStarted') AND FSWOT.[Name] = 'CgnatBatchActivation' AND FSWO.IsRadiusProcessed = 0 AND FSWO.StartDateUtc <= GETUTCDATE())
	)
	ORDER BY ISNULL(FSWO.EndDateUtc, FSWO.UpdateDateUtc)

END