SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetAvailableLanguageDetails')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetAvailableLanguageDetails]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetAvailableLanguageDetails]
    @LanguageCode NVARCHAR(50)
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [AvailableLanguage] WHERE [LanguageCode] = @LanguageCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_LANGUAGE|Available language does not exist.', 16, 1);
        RETURN;
    END
 
    SELECT 
		 [LanguageCode]
		,[LanguageName]
	FROM [AvailableLanguage]
     WHERE [LanguageCode] = @LanguageCode
END
GO
 
COMMIT TRAN
GO