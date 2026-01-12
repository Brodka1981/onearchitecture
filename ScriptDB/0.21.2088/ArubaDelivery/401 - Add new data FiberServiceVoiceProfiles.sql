USE [ArubaDelivery]
GO


-- for PROD: MessageNetFlatId = 4112
IF NOT EXISTS (SELECT 1 FROM FiberServiceVoiceProfiles WHERE FiberServiceVoiceProfileId = 3)
BEGIN

    INSERT INTO FiberServiceVoiceProfiles(FiberServiceVoiceProfileId, MessageNetFlatId, MessageNetPriceListId, IsDefault)
    VALUES (3, 4112, 61542, 0)

END

-- for DEV/TEST: MessageNetFlatId = 3823
-- UPDATE FiberServiceVoiceProfiles
-- SET MessageNetFlatId = 3823
-- WHERE FiberServiceVoiceProfileId = 3