USE [ArubaDelivery]
GO

IF NOT EXISTS(SELECT 1 FROM FiberServiceFlaggedCustomerFlags WHERE FlagId = 5)
BEGIN
    INSERT INTO FiberServiceFlaggedCustomerFlags(FlagId, Code, [Description])
    VALUES (5, 'AntiFraudSameAddressGracePeriodViolated', 'Used to simulate the same address service reactivation grace period violation for the development purposes')
END 
