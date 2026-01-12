USE ArubaDelivery
GO

DECLARE @stdFwRouterId INT = (
	SELECT RT.FiberServiceRouterTypeId
	FROM FiberServiceRouterTypes RT
	JOIN FiberServiceProviders PR ON PR.FiberServiceProviderId = RT.FiberServiceProviderId
	WHERE RT.Code = 'FIBER_ROUTER_FRITZ_7530' AND PR.Code = 'FW'
)

UPDATE FiberServices
SET RouterTypeId = @stdFwRouterId
WHERE ServiceId IN (
	SELECT FS.ServiceId
	FROM FiberServices FS
	JOIN FiberServiceConnectionTypes CT ON CT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
	JOIN FiberServiceProviders CTPR ON CTPR.FiberServiceProviderId = CT.FiberServiceProviderId
	JOIN FiberServiceRouterTypes RT ON RT.FiberServiceRouterTypeId = FS.RouterTypeId
	JOIN FiberServiceProviders RTPR ON RTPR.FiberServiceProviderId = RT.FiberServiceProviderId
	WHERE RT.Code = 'FIBER_ROUTER_FRITZ_7530' AND RTPR.Code = 'OF' AND CTPR.Code = 'FW'
)

-- check:

--SELECT CTPR.Code AS FiberProvider, RT.Code AS RouterCode, RTPR.Code AS RouterProvider, COUNT(1)
--FROM FiberServices FS
--JOIN FiberServiceConnectionTypes CT ON CT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
--JOIN FiberServiceProviders CTPR ON CTPR.FiberServiceProviderId = CT.FiberServiceProviderId
--JOIN FiberServiceRouterTypes RT ON RT.FiberServiceRouterTypeId = FS.RouterTypeId
--JOIN FiberServiceProviders RTPR ON RTPR.FiberServiceProviderId = RT.FiberServiceProviderId
--GROUP BY CTPR.Code, RT.Code, RTPR.Code
