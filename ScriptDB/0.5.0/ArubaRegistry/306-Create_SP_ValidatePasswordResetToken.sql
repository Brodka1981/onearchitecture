SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ValidatePasswordResetToken')
    DROP PROCEDURE dbo.[ValidatePasswordResetToken]
GO

CREATE PROCEDURE [dbo].[ValidatePasswordResetToken]
	@RequestToken varchar(64),
	@TokenValidityHours int,
	@IsValid bit output
AS
BEGIN
	IF EXISTS(SELECT * FROM [dbo].[PasswordResetRequest] 
			  WHERE RequestToken = @RequestToken AND DATEDIFF(minute, CreatedOnUtc, GETUTCDATE()) <= (@TokenValidityHours * 60)) 
		SET @IsValid = 1 
		ELSE SET @IsValid = 0;
END


GO
COMMIT
GO
