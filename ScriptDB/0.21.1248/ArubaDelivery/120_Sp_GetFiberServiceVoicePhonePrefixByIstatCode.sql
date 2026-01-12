USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoicePhonePrefixByIstatCode')
    DROP PROCEDURE [dbo].GetFiberServiceVoicePhonePrefixByIstatCode
GO

CREATE PROCEDURE [dbo].GetFiberServiceVoicePhonePrefixByIstatCode
(
	@IstatCode VARCHAR(10)
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT c.PhonePrefix
		FROM FiberServiceVoicePhonePrefixes c
		WHERE c.IstatCode = CAST(CAST(@IstatCode AS INT) AS VARCHAR)
			--AND c.Suppressed = 0

END
GO
