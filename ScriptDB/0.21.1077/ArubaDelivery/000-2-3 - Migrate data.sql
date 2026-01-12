USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- FiberServices

UPDATE FS
SET FS.ActivationOrderConfirmedOnUtc = FSOAI.PaidOnUtc
FROM FiberServices FS
JOIN FiberServiceOrderAdditionalInfo FSOAI ON FSOAI.FiberServiceOrderAdditionalInfoId = FS.FirstOrderAdditionalInfoId
WHERE FS.ActivationOrderConfirmedOnUtc IS NULL