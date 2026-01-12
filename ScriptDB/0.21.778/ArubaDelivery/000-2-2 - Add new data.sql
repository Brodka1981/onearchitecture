USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- FiberServiceTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceTypes WHERE Code = 'FIBER_BUSINESS')
BEGIN
	INSERT INTO FiberServiceTypes(Id, Code, [Description])
	VALUES (3, 'FIBER_BUSINESS', 'Fibra Business Aruba')
END


-- FiberServiceSupportTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceSupportTypes WHERE Code = 'FIBER_SUPPORT_INCLUDED_BASE')
BEGIN
	INSERT INTO FiberServiceSupportTypes(Code, [Description], OFServiceName)
	VALUES ('FIBER_SUPPORT_INCLUDED_BASE', 'Assistenza H24 (included)', NULL)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceSupportTypes WHERE Code = 'FIBER_SUPPORT_INCLUDED_BUSINESS')
BEGIN
	INSERT INTO FiberServiceSupportTypes(Code, [Description], OFServiceName)
	VALUES ('FIBER_SUPPORT_INCLUDED_BUSINESS', 'Assistenza H24 prioritaria (included)', NULL)
END


-- FiberServiceRouterTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTypes WHERE Code = 'FIBER_ROUTER_FRITZ_7530_BUSINESS')
BEGIN
	INSERT INTO FiberServiceRouterTypes(Code, [Description], OFDeviceType)
	VALUES ('FIBER_ROUTER_FRITZ_7530_BUSINESS', 'Router FritzBox 7530 (business)', 'CPE_ARUBA')
END


-- FiberServiceProfiles

-- FIBER_BUSINESS
DECLARE @fiberBusinessTypeId INT = (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_BUSINESS')

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 4)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (4, '51M', 'OF_51M', @fiberBusinessTypeId, 'AB')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 5)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (5, '205M', 'OF_205M',  @fiberBusinessTypeId, 'CD')
END


-- ConnectivityServiceStatuses

IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'WaitingForIdentityDocument')
BEGIN
	INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
	VALUES (9, 'WaitingForIdentityDocument')
END

IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'WaitingForIdentityDocumentValidation')
BEGIN
	INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
	VALUES (10, 'WaitingForIdentityDocumentValidation')
END

IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'IdentityDocumentValidationFailed')
BEGIN
	INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
	VALUES (11, 'IdentityDocumentValidationFailed')
END