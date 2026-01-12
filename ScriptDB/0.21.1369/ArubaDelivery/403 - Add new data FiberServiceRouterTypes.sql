USE [ArubaDelivery]
GO


DECLARE @fastweb_providerId INT = (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'FW')

SET IDENTITY_INSERT FiberServiceRouterTypes ON

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTypes WHERE FiberServiceRouterTypeId = 5)
BEGIN
	INSERT INTO FiberServiceRouterTypes (FiberServiceRouterTypeId, Code, [Description], OFDeviceType, FiberServiceProviderId)
	VALUES (5, 'FIBER_ROUTER_FRITZ_7530', 'Standard router for Fastweb', 'CPE Fastweb - PREMIUM', @fastweb_providerId)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTypes WHERE FiberServiceRouterTypeId = 6)
BEGIN
	INSERT INTO FiberServiceRouterTypes (FiberServiceRouterTypeId, Code, [Description], OFDeviceType, FiberServiceProviderId)
	VALUES (6, 'FIBER_ROUTER_FRITZ_5530', '2.5Gbps router for Fastweb', 'CPE Fastweb - BASE', @fastweb_providerId)
END

SET IDENTITY_INSERT FiberServiceRouterTypes OFF