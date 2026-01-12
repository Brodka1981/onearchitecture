USE [ArubaDelivery]
GO
    
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServices') AND [name] = 'DeactivationReasonId')
BEGIN
    ALTER TABLE FiberServices ADD DeactivationReasonId INT NULL
END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID('FiberServices') AND [name] = 'FK_FiberServices_FiberServiceDeactivationReasons')
BEGIN
    ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceDeactivationReasons FOREIGN KEY(DeactivationReasonId)
    REFERENCES FiberServiceDeactivationReasons (FiberServiceDeactivationReasonId)

    ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceDeactivationReasons
END