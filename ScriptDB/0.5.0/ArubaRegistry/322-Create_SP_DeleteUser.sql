SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteUser')
    DROP PROCEDURE dbo.[DeleteUser]
GO
CREATE PROCEDURE [dbo].[DeleteUser]
	-- Add the parameters for the stored procedure here
	@UserId int
AS
BEGIN


	BEGIN TRAN [DeleteUserTransaction]
	BEGIN TRY	

		DELETE [dbo].[UserRoles] 
		WHERE UserId = @UserId

		DELETE [dbo].[Users]
		WHERE UserId = @UserId

		COMMIT TRAN [DeleteUserTransaction]
	END TRY
	
	BEGIN CATCH
		ROLLBACK TRAN [DeleteUserTransaction]
	END CATCH  
	
END

GO
COMMIT
GO
