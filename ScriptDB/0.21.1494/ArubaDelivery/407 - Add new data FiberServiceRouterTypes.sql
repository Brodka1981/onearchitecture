USE [ArubaDelivery]
GO


DECLARE @openFiber_providerId INT = (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'OF')

SET IDENTITY_INSERT FiberServiceRouterTypes ON

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTypes WHERE FiberServiceRouterTypeId = 7)
BEGIN
    INSERT INTO FiberServiceRouterTypes (FiberServiceRouterTypeId, Code, [Description], OFDeviceType, FiberServiceProviderId)
    VALUES (7, 'FIBER_ROUTER_ADB_AX3600', '10Gbps router provided by Aruba', NULL, @openFiber_providerId)
END

SET IDENTITY_INSERT FiberServiceRouterTypes OFF