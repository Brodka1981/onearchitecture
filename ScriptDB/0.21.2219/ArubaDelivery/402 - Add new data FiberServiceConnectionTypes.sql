USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypes WHERE Code = 'OF_PACPAL')
BEGIN
    INSERT INTO FiberServiceConnectionTypes (FiberServiceConnectionTypeId, Code, [Name], FiberServiceProviderId, FiberServiceTechnologyId, ProviderProvisioningCode)
    VALUES (6, 'OF_PACPAL', 'Open Fiber PAC/PAL', (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'OF'), (SELECT FiberServiceTechnologyId FROM FiberServiceTechnologies WHERE Code = 'FTTH'), NULL)
END
