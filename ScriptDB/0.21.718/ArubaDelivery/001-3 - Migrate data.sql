USE [ArubaDelivery]
GO

-- FiberServices

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FirstName')
BEGIN
    EXEC sp_executesql N'UPDATE FiberServices SET ContactFirstName = FirstName, ContactLastName = LastName, ContactPhoneNumber = MobilePhoneNumber'
END

UPDATE FiberServices SET ContactPhoneCountryCode = 'IT' WHERE ContactPhoneCountryCode IS NULL

DECLARE @newActivationTypeId INT = (SELECT FiberServiceActivationTypeId FROM FiberServiceActivationTypes WHERE [Name] = 'ActivateNew')
UPDATE FiberServices SET FiberServiceActivationTypeId = @newActivationTypeId WHERE FiberServiceActivationTypeId IS NULL

-- FiberServiceTypes

UPDATE FiberServiceTypes SET [Description] = 'Fibra Aruba' WHERE Code = 'FIBER_BASE'
UPDATE FiberServiceTypes SET [Description] = 'Super Fibra Aruba', Code = 'FIBER_SUPER' WHERE Code = 'FIBER_PRO'


-- FiberServiceProfiles

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'DefaultProfileId')
BEGIN
    EXEC sp_executesql N'UPDATE FS SET FS.ProfileId = FSP.FiberServiceProfileId
    FROM FiberServices FS
    JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
    JOIN FiberServiceProfiles FSP ON FSP.FiberServiceProfileId = FST.DefaultProfileId'
END


-- FiberServiceCvlans

DELETE FROM FiberServiceCvlans WHERE Cvlan = 4094


-- new ConnectivityServiceStatus ActivationSuspended

DECLARE @serviceActivationSuspendedConnectivityStatus INT = (SELECT ConnectivityServiceStatusId FROM ConnectivityServiceStatuses WHERE [Name] = 'ActivationSuspended')
DECLARE @serviceActivationSuspendedInternalStatus INT = (SELECT ServiceStatusID FROM ServiceStatuses WHERE [Name] = 'ActivationSuspension')

UPDATE FiberServices 
SET ConnectivityServiceStatusId = @serviceActivationSuspendedConnectivityStatus 
WHERE ServiceId IN (SELECT ServiceID FROM [Services] WHERE ServiceStatusID = @serviceActivationSuspendedInternalStatus)

-- fix missing data for "azienda" on TEST

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ContactFirstName')
BEGIN
    EXEC sp_executesql N'UPDATE FiberServices SET ContactFirstName = '''' WHERE ContactFirstName IS NULL'
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'ContactLastName')
BEGIN
    EXEC sp_executesql N'UPDATE FiberServices SET ContactLastName = '''' WHERE ContactLastName IS NULL'
END

