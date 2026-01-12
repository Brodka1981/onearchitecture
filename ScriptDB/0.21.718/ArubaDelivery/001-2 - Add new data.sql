USE [ArubaDelivery]
GO

-- FiberServiceProfiles

DECLARE @fiberBaseTypeId INT = (SELECT Id FROM FiberServiceTypes WHERE Code = 'FIBER_BASE')
DECLARE @fiberSuperTypeId INT = (SELECT Id FROM FiberServiceTypes WHERE Code IN ('FIBER_SUPER','FIBER_PRO'))

IF EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 1 AND FiberServiceTypeId IS NULL)
BEGIN
    UPDATE FiberServiceProfiles
    SET FiberServiceTypeId = @fiberBaseTypeId
    WHERE FiberServiceProfileId = 1
END

IF EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 1 AND AreaCode IS NULL)
BEGIN
    UPDATE FiberServiceProfiles
    SET AreaCode = 'AB'
    WHERE FiberServiceProfileId = 1
END

IF EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 2 AND FiberServiceTypeId IS NULL)
BEGIN
    UPDATE FiberServiceProfiles
    SET FiberServiceTypeId = @fiberSuperTypeId
    WHERE FiberServiceProfileId = 2
END

IF EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 2 AND AreaCode IS NULL)
BEGIN
    UPDATE FiberServiceProfiles
    SET AreaCode = 'AB'
    WHERE FiberServiceProfileId = 2
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceProfiles WHERE FiberServiceProfileId = 3)
BEGIN
	INSERT INTO FiberServiceProfiles(FiberServiceProfileId, OFProfile, RadiusProfile, FiberServiceTypeId, AreaCode)
	VALUES (3, '205M', 'OF_205M', @fiberBaseTypeId, 'CD')
END

IF NOT EXISTS (SELECT 1 FROM ConnectivityServiceStatuses WHERE [Name] = 'ActivationSuspended')
BEGIN
	INSERT INTO ConnectivityServiceStatuses(ConnectivityServiceStatusId, [Name])
	VALUES (8, 'ActivationSuspended')
END

-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'AcsConfigurationChecked')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (37, 'AcsConfigurationChecked', 'OLO', 'ACS Provisioning')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'AcsConfigurationCheckFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (38, 'AcsConfigurationCheckFailed', 'OLO', 'ACS Provisioning')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserChecked')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (39, 'RadiusUserChecked', 'OLO', 'Radius Provisioning')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'RadiusUserCheckFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (40, 'RadiusUserCheckFailed', 'OLO', 'Radius Provisioning')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineSuspended')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (41, 'LineSuspended', 'OLO', 'Service Suspension')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineSuspensionFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (42, 'LineSuspensionFailed', 'OLO', 'Service Suspension')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineResumed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (43, 'LineResumed', 'OLO', 'Service Suspension')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineResumeFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (44, 'LineResumeFailed', 'OLO', 'Service Suspension')

-- FiberServiceWorkOrderStatuses

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'SuspensionNotStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (21, 'SuspensionNotStarted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'SuspensionStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (22, 'SuspensionStarted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'SuspensionCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (23, 'SuspensionCompleted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'ResumeCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (24, 'ResumeCompleted')

-- FiberServiceWorkOrderTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'Suspension')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (4, 'Suspension')

-- ServiceStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'SuspendingError')
    INSERT INTO ServiceStatuses(ServiceStatusID, [Name])
    VALUES (21, 'SuspendingError')