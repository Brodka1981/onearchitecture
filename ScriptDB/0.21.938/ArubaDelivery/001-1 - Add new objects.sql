USE [ArubaDelivery]
GO

-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'StaticIpv6AdditionalServiceId')
BEGIN
	ALTER TABLE FiberServices ADD StaticIpv6AdditionalServiceId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'StaticIpv4AdditionalServiceId')
BEGIN
	ALTER TABLE FiberServices ADD StaticIpv4AdditionalServiceId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_StaticIpv6AdditionalService')
BEGIN
	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_StaticIpv6AdditionalService FOREIGN KEY(StaticIpv6AdditionalServiceId)
	REFERENCES FiberServiceAdditionalServices(FiberServiceAdditionalServiceId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_StaticIpv6AdditionalService
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_StaticIpv4AdditionalService')
BEGIN
	ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_StaticIpv4AdditionalService FOREIGN KEY(StaticIpv4AdditionalServiceId)
	REFERENCES FiberServiceAdditionalServices(FiberServiceAdditionalServiceId)

	ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_StaticIpv4AdditionalService
END
