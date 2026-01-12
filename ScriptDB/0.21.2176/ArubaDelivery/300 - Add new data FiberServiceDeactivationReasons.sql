USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceDeactivationReasons)
BEGIN
    INSERT INTO FiberServiceDeactivationReasons(FiberServiceDeactivationReasonId, [Name])
    VALUES 
        (1, 'NotAvailable'),
        (2, 'Standard'),
        (3, 'Unpaid'),
        (4, 'Withdrawal'),
        (5, 'Fraud')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceDeactivationReasons WHERE FiberServiceDeactivationReasonId = 6)
BEGIN
    INSERT INTO FiberServiceDeactivationReasons(FiberServiceDeactivationReasonId, [Name])
    VALUES (6, 'Migration')
END
