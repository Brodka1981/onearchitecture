USE [ArubaDelivery]
GO

-- FiberServiceTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'IsStaticIpv4Included')
BEGIN
    ALTER TABLE FiberServiceTypes ADD IsStaticIpv4Included BIT NOT NULL DEFAULT 0
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'InitialVoiceProfileId')
BEGIN
    ALTER TABLE FiberServiceTypes ADD InitialVoiceProfileId INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'FK_FiberServiceTypes_FiberServiceVoiceProfiles')
BEGIN
    ALTER TABLE FiberServiceTypes WITH CHECK ADD CONSTRAINT FK_FiberServiceTypes_FiberServiceVoiceProfiles FOREIGN KEY(InitialVoiceProfileId)
    REFERENCES FiberServiceVoiceProfiles(FiberServiceVoiceProfileId)

    ALTER TABLE FiberServiceTypes CHECK CONSTRAINT FK_FiberServiceTypes_FiberServiceVoiceProfiles
END

-- FiberServiceExtraCostTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceExtraCostTypes') AND [name] = 'ParentProductCode')
BEGIN
    ALTER TABLE FiberServiceExtraCostTypes ADD ParentProductCode VARCHAR(50) NULL
END