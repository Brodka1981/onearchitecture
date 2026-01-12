USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceRouterTypes') AND [name] = 'FiberServiceProviderId')
BEGIN
    ALTER TABLE FiberServiceRouterTypes ADD FiberServiceProviderId INT NULL -- CHANGE TO NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceRouterTypes') AND [name] = 'FK_FiberServiceRouterTypes_FiberServiceProviders')
BEGIN
    ALTER TABLE FiberServiceRouterTypes WITH CHECK ADD CONSTRAINT FK_FiberServiceRouterTypes_FiberServiceProviders FOREIGN KEY(FiberServiceProviderId)
    REFERENCES FiberServiceProviders(FiberServiceProviderId)

    ALTER TABLE FiberServiceRouterTypes CHECK CONSTRAINT FK_FiberServiceRouterTypes_FiberServiceProviders
END