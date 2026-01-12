USE [ArubaDelivery]
GO


-- FiberServiceAdditionalServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'ActivationWorkOrderId')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD ActivationWorkOrderId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'DeactivationWorkOrderId')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD DeactivationWorkOrderId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'InstanceIndex')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD InstanceIndex INT NOT NULL DEFAULT(0)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'LastChangeId')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD LastChangeId INT NOT NULL DEFAULT(0)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'AlwaysBillFromDate')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD AlwaysBillFromDate DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'AlwaysBillToDate')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD AlwaysBillToDate DATETIME NULL
END
GO


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'FK_FiberServiceAdditionalServices_ActivationWorkOrders')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalServices_ActivationWorkOrders FOREIGN KEY(ActivationWorkOrderId)
    REFERENCES FiberServiceWorkOrders (FiberServiceWorkOrderId)

    ALTER TABLE FiberServiceAdditionalServices CHECK CONSTRAINT FK_FiberServiceAdditionalServices_ActivationWorkOrders
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'FK_FiberServiceAdditionalServices_DeactivationWorkOrders')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalServices_DeactivationWorkOrders FOREIGN KEY(DeactivationWorkOrderId)
    REFERENCES FiberServiceWorkOrders (FiberServiceWorkOrderId)

    ALTER TABLE FiberServiceAdditionalServices CHECK CONSTRAINT FK_FiberServiceAdditionalServices_DeactivationWorkOrders
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'IX_FiberServiceAdditionalServices_Instance')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceAdditionalServices_Instance ON FiberServiceAdditionalServices(FiberServiceId, AdditionalServiceTypeId, InstanceIndex) WHERE InstanceIndex != 0;
END