USE [ArubaDelivery]
GO


UPDATE FS
SET ContractEndDate = DATEADD(MONTH, FST.DefaultContractDurationMonths, CAST(S.ActivatedOnUtc AS DATE))
FROM FiberServices FS
JOIN [Services] S ON S.ServiceID = FS.ServiceId
JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceType
WHERE S.ActivatedOnUtc IS NOT NULL AND FS.ContractEndDate IS NULL

-- check:
-- SELECT S.ActivatedOnUtc, FS.ContractEndDate, FST.DefaultContractDurationMonths
-- FROM FiberServices FS
-- JOIN [Services] S ON S.ServiceID = FS.ServiceId
-- JOIN FiberServiceTypes FST ON FST.Id = FS.FiberServiceT
-- WHERE ActivatedOnUtc IS NOT NULL