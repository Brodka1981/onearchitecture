USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServicePendingProvisioningFinalizations')
    DROP PROCEDURE [dbo].[GetFiberServicePendingProvisioningFinalizations]
GO

CREATE PROCEDURE [dbo].[GetFiberServicePendingProvisioningFinalizations]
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
    ORDER BY FSWO.EndDateUtc

END