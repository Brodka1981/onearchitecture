USE ArubaDelivery

UPDATE FS
SET FS.ProfileId = P.FiberServiceProfileId
FROM FiberServices FS
JOIN Services S ON S.ServiceID = FS.ServiceId
JOIN ServiceOrdersToProcess SOTP ON SOTP.OrderId = S.OrderID AND SOTP.ServiceId = S.ServiceID
LEFT JOIN FiberServiceAdditionalServices FSAS ON FSAS.FiberServiceId = FS.ServiceId AND FSAS.AdditionalServiceTypeId = 4 -- extra upload
LEFT JOIN FiberServiceProfiles P ON P.IsActive = 1 
	AND P.FiberServiceTypeId = FS.FiberServiceType 
	AND P.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId  
	AND (P.FiberServiceConnectionTypeVariantId IS NULL AND FS.FiberServiceConnectionTypeVariantId IS NULL OR P.FiberServiceConnectionTypeVariantId = FS.FiberServiceConnectionTypeVariantId)
	AND P.AreaCode = FS.AreaCode 
	AND (P.ExtraUploadAdditionalServiceTypeId IS NULL AND FSAS.FiberServiceAdditionalServiceId IS NULL OR P.ExtraUploadAdditionalServiceTypeId = FSAS.AdditionalServiceTypeId)
WHERE SOTP.Processed = 1
	AND (FS.ConnectivityServiceStatusId = 3 OR FS.FiberServiceActivationTypeId = 4 AND FS.ActivatingMigrationId IS NULL) -- cancelled or migration (pre phase 3)
	AND FS.ProfileId IS NULL
	AND P.FiberServiceProfileId IS NOT NULL
