SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPasswordResetRequestByToken')
    DROP PROCEDURE dbo.[GetPasswordResetRequestByToken]
GO

CREATE PROCEDURE [dbo].[GetPasswordResetRequestByToken]
	@RequestToken varchar(64)
AS
BEGIN
	SELECT 
		PasswordResetRequestID,
		RequestToken,
		UserID,
		IsProcessed,
		CreatedOnUtc,
		CreatedBy,
		ModifyOnUtc,
		ModifiedBy
	FROM [dbo].[PasswordResetRequest] 
	WHERE RequestToken = @RequestToken
END


GO
COMMIT
GO
