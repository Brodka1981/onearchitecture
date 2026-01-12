USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_DeleteAvailableLanguage]    Script Date: 17/03/2021 10:04:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_DeleteAvailableLanguage')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_DeleteAvailableLanguage]
GO
 


CREATE PROCEDURE [dbo].[USP_ServiceExpiry_DeleteAvailableLanguage]
	@LanguageCode NVARCHAR(50)
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM [AvailableLanguage] WHERE [LanguageCode] = @LanguageCode)
	BEGIN
		RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_LANGUAGE|Language does not exist.', 16, 1);
		RETURN;
	END

	DELETE [AvailableLanguage] WHERE [LanguageCode] = @LanguageCode

END
GO


