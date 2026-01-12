USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceRouterReturns')
BEGIN

    CREATE TABLE FiberServiceRouterReturns
    (
        RouterReturnId INT IDENTITY(1,1) NOT NULL,
        FiberServiceId INT NOT NULL,
        WorkOrderId INT NOT NULL,
        ProcessingStartedOnUtc DATETIME NOT NULL,
        PickupCode NVARCHAR(50) NULL,
        PickupScheduledOnUtc DATETIME,
        ReturnedOnUtc DATETIME,
        OrderId INT NULL,
        IsCustomerUnreachable BIT NOT NULL DEFAULT(0),
        ChangeNumber INT NOT NULL DEFAULT(1),
    CONSTRAINT PK_FiberServiceRouterReturns PRIMARY KEY CLUSTERED (RouterReturnId ASC)
    )

END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceRouterReturns') AND [name] = 'FK_FiberServiceRouterReturns_FiberServices')
BEGIN
    ALTER TABLE FiberServiceRouterReturns WITH CHECK ADD CONSTRAINT FK_FiberServiceRouterReturns_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberServiceRouterReturns CHECK CONSTRAINT FK_FiberServiceRouterReturns_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceRouterReturns') AND [name] = 'FK_FiberServiceRouterReturns_FiberServiceWorkOrders')
BEGIN
    ALTER TABLE FiberServiceRouterReturns WITH CHECK ADD CONSTRAINT FK_FiberServiceRouterReturns_FiberServiceWorkOrders FOREIGN KEY(WorkOrderId)
    REFERENCES FiberServiceWorkOrders (FiberServiceWorkOrderId)

    ALTER TABLE FiberServiceRouterReturns CHECK CONSTRAINT FK_FiberServiceRouterReturns_FiberServiceWorkOrders
END