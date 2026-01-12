USE ArubaDelivery

BEGIN TRANSACTION

DECLARE @InitialRequestDates TABLE (ServiceId INT, RequestDate DATETIME)

INSERT INTO @InitialRequestDates
SELECT FS.ServiceId, CAST(MIN(FSWO.StartDateUtc) AS DATE)
FROM FiberServices FS
JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
JOIN FiberServiceActivationTypes FSAT ON FSAT.FiberServiceActivationTypeId = FS.FiberServiceActivationTypeId
JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
JOIN FiberServiceWorkOrderTypes FSWOT ON FSWOT.FiberServiceWorkOrderTypeId = FSWO.FiberServiceWorkOrderTypeId
WHERE FST.IsMise = 1 
	AND FS.MiseVoucherRequestDate IS NULL
	AND FSAT.IsNewDelivery = 1
	AND FSWOT.[Name] = 'Activation'
GROUP BY FS.ServiceId

INSERT INTO @InitialRequestDates
SELECT FS.ServiceId, CAST(MIN(FSWO.StartDateUtc) AS DATE)
FROM FiberServices FS
JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
JOIN FiberServiceActivationTypes FSAT ON FSAT.FiberServiceActivationTypeId = FS.FiberServiceActivationTypeId
JOIN FiberServiceWorkOrders FSWO ON FSWO.FiberServiceId = FS.ServiceId
JOIN FiberServiceWorkOrderTypes FSWOT ON FSWOT.FiberServiceWorkOrderTypeId = FSWO.FiberServiceWorkOrderTypeId
WHERE FST.IsMise = 1 
	AND FS.MiseVoucherRequestDate IS NULL
	AND FSAT.IsMigration = 1
	AND FSWOT.[Name] = 'MigrationInO2o'
GROUP BY FS.ServiceId

UPDATE FS
SET FS.MiseVoucherRequestDate = IRD.RequestDate
FROM FiberServices FS
JOIN @InitialRequestDates IRD ON IRD.ServiceId = FS.ServiceId

COMMIT
