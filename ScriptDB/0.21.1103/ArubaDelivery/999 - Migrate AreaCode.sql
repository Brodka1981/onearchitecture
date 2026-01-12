USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

UPDATE FS
SET FS.AreaCode = FSP.AreaCode
FROM FiberServices FS
JOIN FiberServiceProfiles FSP ON FSP.FiberServiceProfileId = FS.ProfileId
WHERE FS.AreaCode IS NULL
