USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetLookupValues_Languages')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetLookupValues_Languages]
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetLookupValues_Languages]	
AS
BEGIN

	SELECT [LanguageID],[IsoCode],[Name]
	  FROM [Languages]

END
GO

COMMIT TRAN
