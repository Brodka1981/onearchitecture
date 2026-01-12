SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateUser')
    DROP PROCEDURE dbo.[UpdateUser]
GO


CREATE PROCEDURE [dbo].[UpdateUser]
	-- Add the parameters for the stored procedure here
	@UserId int, 
	@SubjectId int,
	@StatusId int
	
AS
BEGIN
	UPDATE [dbo].[Users]
	   SET [StatusId] = @StatusId,
	       [SubjectId] = @SubjectId			
	 WHERE UserId = @UserId
END





GO
COMMIT
GO
