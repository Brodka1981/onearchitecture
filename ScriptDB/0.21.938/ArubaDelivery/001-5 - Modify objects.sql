USE [ArubaDelivery]
GO

-- FiberServiceIpAddresses

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceIpAddresses') AND [name] = 'FK_FiberServiceIpAddresses_FiberServiceIpAddressTypes')
BEGIN
	ALTER TABLE FiberServiceIpAddresses WITH CHECK ADD CONSTRAINT FK_FiberServiceIpAddresses_FiberServiceIpAddressTypes FOREIGN KEY(IpAddressTypeId)
	REFERENCES FiberServiceIpAddressTypes(FiberServiceIpAddressTypeId)

	ALTER TABLE FiberServiceIpAddresses CHECK CONSTRAINT FK_FiberServiceIpAddresses_FiberServiceIpAddressTypes
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceIpAddresses') AND [name] = 'FK_FiberServiceIpAddresses_FiberServices')
BEGIN
	ALTER TABLE FiberServiceIpAddresses WITH CHECK ADD CONSTRAINT FK_FiberServiceIpAddresses_FiberServices FOREIGN KEY(FiberServiceId)
	REFERENCES FiberServices(ServiceId)

	ALTER TABLE FiberServiceIpAddresses CHECK CONSTRAINT FK_FiberServiceIpAddresses_FiberServices
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceIpAddresses') AND [name]='IX_FiberServiceIpAddresses_OneOfType')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceIpAddresses_OneOfType ON FiberServiceIpAddresses(IpAddressTypeId, FiberServiceId) WHERE FiberServiceId IS NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceIpAddresses') AND [name]='IX_FiberServiceIpAddresses_Seek')
BEGIN
	CREATE NONCLUSTERED INDEX IX_FiberServiceIpAddresses_Seek ON FiberServiceIpAddresses(FiberServiceId, IpAddressTypeId, [Order], Geocode, FreedOnUtc) INCLUDE(IpAddress);
END
