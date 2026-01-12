SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Office365RefreshTokens_Create')
   EXEC('DROP PROCEDURE USP_Office365RefreshTokens_Create')
GO

EXEC('CREATE PROCEDURE USP_Office365RefreshTokens_Create AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Office365RefreshTokens_Create
	@Value varchar(4000),
	@Invalid bit,
	@CreatedOnUtc datetime,
	@CreatedBy varchar(64),
	@ID int OUTPUT
AS
BEGIN
	
	INSERT INTO Office365RefreshTokens
	(
		Value,
		Invalid,
		CreatedOnUtc,
		CreatedBy
	) VALUES
	(
		@Value,
		@Invalid,
		@CreatedOnUtc,
		@CreatedBy
	)
		
	SET @ID = SCOPE_IDENTITY()
END

GO

COMMIT
GO