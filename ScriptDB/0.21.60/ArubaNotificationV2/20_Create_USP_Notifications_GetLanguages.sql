SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetLanguages')
	DROP PROCEDURE [dbo].[USP_Notifications_GetLanguages]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetLanguages]	
AS
BEGIN

	SELECT [LanguageID], [IsoCode], [Name] FROM [Languages]

END

GO

COMMIT TRAN
GO
