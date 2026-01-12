SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GeneratePasswordResetRequest')
    DROP PROCEDURE dbo.[GeneratePasswordResetRequest]
GO

CREATE PROCEDURE [dbo].[GeneratePasswordResetRequest]
	@RequestToken varchar(64),
	@UserID int,
	@CreatedBy varchar(64)
AS
BEGIN
	
	INSERT INTO [dbo].[PasswordResetRequest]
	(
		RequestToken, 
		UserID, 
		CreatedOnUtc,
		CreatedBy
	)
	VALUES
	(
		@RequestToken,
		@UserID, 
		GETUTCDATE(),
		@CreatedBy
	)

END


GO
COMMIT
GO
