USE [ArubaDelivery]
GO


UPDATE FiberServiceRouterTasks
SET AcsTemplateName = 'Aruba_Voip_Dispatch_ZTE-H3140_v2.2'
WHERE FiberServiceRouterTaskCode = 'SetupVoip' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H3140'
