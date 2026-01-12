USE [ArubaDelivery]
GO

-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'RouterReturnId')
BEGIN
    ALTER TABLE FiberServices ADD RouterReturnId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_FiberServiceRouterReturns')
BEGIN
	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceRouterReturns FOREIGN KEY(RouterReturnId)
	REFERENCES FiberServiceRouterReturns(RouterReturnId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceRouterReturns
END