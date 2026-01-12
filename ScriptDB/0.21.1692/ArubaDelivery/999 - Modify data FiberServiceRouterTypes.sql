USE [ArubaDelivery]
GO


-- FiberServiceRouterTypes

UPDATE FiberServiceRouterTypes
SET DefaultCgnatState = 0
WHERE Code = 'FIBER_ROUTER_ADB_AX3600' AND DefaultCgnatState = 1