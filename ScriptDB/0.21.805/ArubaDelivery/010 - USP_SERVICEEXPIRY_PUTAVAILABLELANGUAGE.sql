SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PutAvailableLanguage')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_PutAvailableLanguage]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_PutAvailableLanguage]
	@LanguageCode NVARCHAR(50),
	@LanguageName NVARCHAR(50)
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [dbo].[AvailableLanguage] WHERE [LanguageCode]  = @LanguageCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_CONFIGURATION_LANGUAGE_CODE_NOT_EXISTS|No language with the provided LanguageCode found.', 16, 1);
        RETURN;
    END
	   
	UPDATE [dbo].[AvailableLanguage]
	 SET [LanguageName] = @LanguageName
    WHERE [LanguageCode] = @LanguageCode 

END
GO
 
COMMIT TRAN
GO