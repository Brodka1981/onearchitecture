SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PostAvailableLanguage')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_PostAvailableLanguage]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_PostAvailableLanguage]
    @LanguageCode NVARCHAR(10),
	@LanguageName NVARCHAR(100)
AS
BEGIN
     
    IF EXISTS(SELECT TOP 1 1 FROM [dbo].[AvailableLanguage] WHERE [LanguageCode]  = @LanguageCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_AVAILABLELANGUAGE_LANGUAGE_CODE_ALREADY_EXISTS|Language already exists for the same language code.', 16, 1);
        RETURN;
    END
     
	INSERT INTO [dbo].[AvailableLanguage]
           ([LanguageCode]
           ,[LanguageName])
     VALUES
           (@LanguageCode
           ,@LanguageName)


END
GO
 
COMMIT TRAN
GO