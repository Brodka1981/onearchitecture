USE [ArubaDelivery]
GO


-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ActivationWorkOrderId')
BEGIN
    ALTER TABLE FiberServices ADD ActivationWorkOrderId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_FiberServiceWorkOrders')
BEGIN
    ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceWorkOrders FOREIGN KEY(ActivationWorkOrderId)
    REFERENCES FiberServiceWorkOrders(FiberServiceWorkOrderId)

    ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceWorkOrders
END