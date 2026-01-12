USE [ArubaDelivery]
GO


DECLARE @openFiber_providerId INT = (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'OF')

UPDATE FiberServiceRouterTypes
SET FiberServiceProviderId = @openFiber_providerId,
    [Description] = 'Standard router for OpenFiber'
WHERE Code = 'FIBER_ROUTER_FRITZ_7530' AND FiberServiceProviderId IS NULL

UPDATE FiberServiceRouterTypes
SET FiberServiceProviderId = @openFiber_providerId,
    [Description] = 'Standard router for Fibra Aruba Extra'
WHERE Code = 'FIBER_ROUTER_FRITZ_7530_EXT' AND FiberServiceProviderId IS NULL

UPDATE FiberServiceRouterTypes
SET FiberServiceProviderId = @openFiber_providerId,
    [Description] = 'New OpenFiber router for testing purposes, not sold yet'
WHERE Code = 'FIBER_ROUTER_PLACEHOLDER_1' AND FiberServiceProviderId IS NULL

UPDATE FiberServiceRouterTypes
SET FiberServiceProviderId = @openFiber_providerId,
    [Description] = '2.5Gbps router for OpenFiber'
WHERE Code = 'FIBER_ROUTER_FRITZ_5530' AND FiberServiceProviderId IS NULL