SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Office365RefreshTokens_Invalidate')
   EXEC('DROP PROCEDURE USP_Office365RefreshTokens_Invalidate')
GO

EXEC('CREATE PROCEDURE USP_Office365RefreshTokens_Invalidate AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Office365RefreshTokens_Invalidate
	@ID int
AS
BEGIN
	
	UPDATE Office365RefreshTokens
	SET Invalid = 1
	WHERE ID = @ID

END

GO

COMMIT
GO