USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoiceProfiles')
    DROP PROCEDURE [dbo].GetFiberServiceVoiceProfiles
GO

CREATE PROCEDURE [dbo].GetFiberServiceVoiceProfiles
AS
BEGIN
	SELECT FiberServiceVoiceProfileId, MessageNetFlatId, MessageNetPriceListId, IsDefault
		FROM FiberServiceVoiceProfiles
END
