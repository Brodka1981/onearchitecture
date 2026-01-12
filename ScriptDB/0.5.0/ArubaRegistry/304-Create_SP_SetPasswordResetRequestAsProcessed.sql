SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetPasswordResetRequestAsProcessed')
    DROP PROCEDURE dbo.[SetPasswordResetRequestAsProcessed]
GO

CREATE PROCEDURE [dbo].[SetPasswordResetRequestAsProcessed]
	@RequestToken varchar(64),
	@ModifiedBy varchar(64)
AS
BEGIN
	UPDATE [dbo].[PasswordResetRequest]
	SET IsProcessed = 1,
		ModifiedBy = @ModifiedBy,
		ModifyOnUtc = GETUTCDATE()
	WHERE RequestToken = @RequestToken
END


GO
COMMIT
GO
