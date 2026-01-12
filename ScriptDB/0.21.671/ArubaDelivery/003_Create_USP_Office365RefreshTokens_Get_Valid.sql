SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Office365RefreshTokens_Get_Valid')
   EXEC('DROP PROCEDURE USP_Office365RefreshTokens_Get_Valid')
GO

EXEC('CREATE PROCEDURE USP_Office365RefreshTokens_Get_Valid AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Office365RefreshTokens_Get_Valid
AS
BEGIN
	
	SELECT TOP 1 ID, Value, CreatedOnUtc
	FROM Office365RefreshTokens
	WHERE Invalid = 0

END

GO

COMMIT
GO