SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeletePasswordResetToken')
    DROP PROCEDURE dbo.[DeletePasswordResetToken]
GO

CREATE PROCEDURE [dbo].[DeletePasswordResetToken]
	@RequestToken varchar(64)
AS
BEGIN
	DELETE FROM [dbo].[PasswordResetRequest]
	WHERE RequestToken = @RequestToken AND IsProcessed = 0
END


GO
COMMIT
GO
