USE [ArubaDelivery]
GO


IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceRouterTypes') AND [name] = 'FiberServiceProviderId' AND is_nullable = 1)
BEGIN
    ALTER TABLE FiberServiceRouterTypes ALTER COLUMN FiberServiceProviderId INT NOT NULL
END