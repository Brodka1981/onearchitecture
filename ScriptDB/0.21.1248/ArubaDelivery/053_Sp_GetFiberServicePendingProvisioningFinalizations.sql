USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

ALTER PROCEDURE [dbo].[GetFiberServicePendingProvisioningFinalizations]
AS
BEGIN

    SELECT FS.ServiceId,
		FSWO.FiberServiceWorkOrderId,
		FSWO.OrderCodeOLO,
		FSWO.OrderId,
		FS.OFResourceId,
		FS.IsMiseProcessFinalized
    FROM FiberServiceWorkOrders FSWO
	JOIN FiberServices FS ON FS.ServiceId = FSWO.FiberServiceId
    WHERE FSWO.IsFinalized = 0 AND FSWO.EndDateUtc IS NOT NULL
		AND FSWO.FiberServiceWorkOrderTypeId <> 13
    ORDER BY FSWO.EndDateUtc

END
GO
