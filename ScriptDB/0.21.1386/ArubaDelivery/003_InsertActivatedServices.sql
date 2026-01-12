USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

BEGIN TRANSACTION
SET TRANSACTION ISOLATION LEVEL READ COMMITTED

INSERT INTO FiberServiceMetrics
SELECT fs.ServiceId,
		NULL, NULL, -- Aruba
		NULL, NULL, -- Provider
		NULL, -- Agreed
		NULL, NULL, -- ActivationDuration
		NULL, NULL, -- DelayDays
		NULL, 0, NULL -- LastUpdate, IsFinalized, Errors
	FROM FiberServices fs
	JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId = fs.ServiceId AND fswo.FiberServiceWorkOrderStatusId = 9
	LEFT JOIN FiberServiceMetrics fsm ON fsm.ServiceId=fs.ServiceId
	WHERE fsm.ServiceId IS NULL

COMMIT TRANSACTION
GO
