USE [ArubaDelivery]
GO


-- FiberServiceRouterTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceRouterTypes') AND [name] = 'DefaultCgnatState')
BEGIN
    ALTER TABLE FiberServiceRouterTypes ADD DefaultCgnatState BIT NOT NULL DEFAULT(1)
END