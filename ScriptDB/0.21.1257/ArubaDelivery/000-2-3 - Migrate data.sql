USE [ArubaDelivery]
GO

-- FiberServiceAdditionalServiceTypes

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceAdditionalServiceTypes') AND [name] = 'IsExtraUpload')
BEGIN
    EXEC('UPDATE FiberServiceAdditionalServiceTypes
          SET IsExtraBandwidth = 1
          WHERE IsExtraUpload = 1')
END


-- FiberServiceProfiles

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceProfiles') AND [name] = 'ExtraUploadAdditionalServiceTypeId')
BEGIN
    EXEC('UPDATE FiberServiceProfiles
          SET ExtraBandwidthAdditionalServiceTypeId = ExtraUploadAdditionalServiceTypeId
          WHERE ExtraUploadAdditionalServiceTypeId IS NOT NULL')
END