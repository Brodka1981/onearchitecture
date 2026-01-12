USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetFiberServicePendingRadiusProvisionings')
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
		FSWO.OFServiceId,
		ISNULL(FSWO.EndDateUtc, FSWO.UpdateDateUtc)
    FROM FiberServiceWorkOrders FSWO
	JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
	JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
    WHERE FSWO.OFServiceId IS NOT NULL
		AND ((FSWOS.[Name] IN ('ActivationAccepted', 'ActivationAcceptSuspended', 'ActivationCompleted', 'DeactivationStarted', 'DeactivationCompleted', 'DeactivationFailed') AND FSWO.IsRadiusProcessed = 0)
			OR (FSWOS.[Name] IN ('ActivationAcquireFailed', 'ActivationAcceptFailed', 'ActivationCancelled', 'ActivationCompleteFailed') AND FSWO.IsRadiusProcessed IS NOT NULL))

	UNION ALL

    SELECT FS.ServiceId,
		FSWO.FiberServiceWorkOrderId,
		FSWO.OrderCodeOLO,
		FSWO.OrderId,
		FSWO.FiberServiceWorkOrderStatusId,
		FS.OFResourceId,
		FSWO.OFServiceId,
		ISNULL(FSWO.EndDateUtc, FSWO.UpdateDateUtc)
    FROM FiberServiceWorkOrders FSWO
	JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
	JOIN FiberServiceWorkOrderStatuses FSWOS ON FSWOS.FiberServiceWorkOrderStatusId = FSWO.FiberServiceWorkOrderStatusId
	LEFT JOIN FiberServiceAdditionalServices FSAS ON FSAS.PendingWorkOrderId = FSWO.FiberServiceWorkOrderId
    WHERE FSWO.OFServiceId IS NOT NULL
		AND FSWO.IsRadiusProcessed = 0
		AND (FSWOS.[Name] IN ('StaticIpv6ActivationNotStarted', 'StaticIpv6ActivationStarted', 'StaticIpv4ActivationNotStarted', 'StaticIpv4ActivationStarted')
			OR (FSWOS.[Name] IN ('StaticIpv6DeactivationNotStarted', 'StaticIpv6DeactivationStarted', 'StaticIpv4DeactivationNotStarted', 'StaticIpv4DeactivationStarted') AND (FSAS.DeactivationScheduledOnUtc IS NULL OR CAST(FSAS.DeactivationScheduledOnUtc AS DATE) <= CAST(GETDATE() AS DATE)))
		)

    ORDER BY ISNULL(FSWO.EndDateUtc, FSWO.UpdateDateUtc)

END
