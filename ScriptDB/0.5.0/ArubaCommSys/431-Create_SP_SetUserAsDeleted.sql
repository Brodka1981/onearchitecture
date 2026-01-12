SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetUserAsDeleted')
    DROP PROCEDURE dbo.[SetUserAsDeleted]
GO

CREATE PROCEDURE [dbo].[SetUserAsDeleted]
	-- Add the parameters for the stored procedure here
	@UserId int 
AS
BEGIN
	UPDATE [dbo].[Users]
		SET [StatusId] = '99'
		WHERE UserId = @UserId
END



GO
COMMIT
GO
