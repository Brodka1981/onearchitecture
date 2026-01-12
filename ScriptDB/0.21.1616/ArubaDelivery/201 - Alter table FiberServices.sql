USE [ArubaDelivery]
GO


-- FIberServices
    
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'SuspensionReasonId')
BEGIN
    ALTER TABLE FiberServices ADD SuspensionReasonId INT NULL
END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_FiberServiceSuspensionReasons')
BEGIN
    ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceSuspensionReasons FOREIGN KEY(SuspensionReasonId)
    REFERENCES FiberServiceSuspensionReasons (FiberServiceSuspensionReasonId)

    ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceSuspensionReasons
END