USE [ArubaDelivery]
GO


-- FiberServiceAdditionalServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'LinkedAdditionalServiceId')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices ADD LinkedAdditionalServiceId INT NULL
END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceAdditionalServices') AND [name] = 'FK_FiberServiceAdditionalServices_LinkedAdditionalServices')
BEGIN
    ALTER TABLE FiberServiceAdditionalServices WITH CHECK ADD CONSTRAINT FK_FiberServiceAdditionalServices_LinkedAdditionalServices FOREIGN KEY(LinkedAdditionalServiceId)
    REFERENCES FiberServiceAdditionalServices (FiberServiceAdditionalServiceId)

    ALTER TABLE FiberServiceAdditionalServices CHECK CONSTRAINT FK_FiberServiceAdditionalServices_LinkedAdditionalServices
END