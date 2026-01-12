USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceIpAddressTypes WHERE [Name] = 'CGNAT')
BEGIN
	INSERT INTO FiberServiceIpAddressTypes(FiberServiceIpAddressTypeId, [Name])
	VALUES (3, 'CGNAT')
END