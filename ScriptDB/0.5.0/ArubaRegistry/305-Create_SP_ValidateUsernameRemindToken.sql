SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ValidateUsernameRemindToken')
    DROP PROCEDURE dbo.[ValidateUsernameRemindToken]
GO

CREATE PROCEDURE [dbo].[ValidateUsernameRemindToken]
	@RequestToken varchar(64),
	@TokenValidityHours int
AS
BEGIN
	DECLARE @IsValid bit
	IF EXISTS(SELECT * FROM [dbo].[UsernameRemindRequest]
			  WHERE RequestToken = @RequestToken AND DATEDIFF(minute, CreatedOnUtc, GETUTCDATE()) <= (@TokenValidityHours * 60)) 
		SET @IsValid = 1 
		ELSE SET @IsValid = 0;
	SELECT @IsValid
END


GO
COMMIT
GO
