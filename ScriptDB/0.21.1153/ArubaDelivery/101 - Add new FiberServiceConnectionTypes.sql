USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL')
	INSERT INTO FiberServiceConnectionTypes(FiberServiceConnectionTypeId, Code, [Name], FiberServiceProviderId)
	VALUES (4, 'FW_VDSL', 'Fastweb VDSL', (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'FW'))

IF NOT EXISTS (SELECT 1 FROM FiberServiceConnectionTypes WHERE Code = 'FW_VDSL_VULA_TI')
	INSERT INTO FiberServiceConnectionTypes(FiberServiceConnectionTypeId, Code, [Name], FiberServiceProviderId)
	VALUES (5, 'FW_VDSL_VULA_TI', 'Fastweb VDSL VULA TI', (SELECT FiberServiceProviderId FROM FiberServiceProviders WHERE Code = 'FW'))