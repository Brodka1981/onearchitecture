USE [ArubaDelivery]
GO


-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IsCgnatEnabled')
BEGIN
	ALTER TABLE FiberServices ADD IsCgnatEnabled BIT NOT NULL DEFAULT(0)
END


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'CgnatPendingWorkOrderId')
BEGIN
	ALTER TABLE FiberServices ADD CgnatPendingWorkOrderId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServicesCgnatPendingWorkOrder_FiberServiceWorkOrders')
BEGIN
	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServicesCgnatPendingWorkOrder_FiberServiceWorkOrders FOREIGN KEY(CgnatPendingWorkOrderId)
	REFERENCES FiberServiceWorkOrders(FiberServiceWorkOrderId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServicesCgnatPendingWorkOrder_FiberServiceWorkOrders
END