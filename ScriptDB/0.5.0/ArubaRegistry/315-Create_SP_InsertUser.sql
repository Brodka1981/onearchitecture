SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertUser')
    DROP PROCEDURE dbo.[InsertUser]
GO


CREATE PROCEDURE [dbo].[InsertUser]
	-- Add the parameters for the stored procedure here
	@StatusId int,
	@CreatedBy varchar(64),
	@ModifiedBy varchar(64),
	@CompanyId int,
	@UserName nvarchar(50),
	@RoleId int,
	@SubjectId int, 
	@UserId int output
AS
BEGIN


	BEGIN TRAN [Tran1]
	BEGIN TRY	

		INSERT INTO [dbo].[Users] WITH (TABLOCK)
			   ([Username]
			   ,[StatusId]
			   ,[CreatedOnUtc]
			   ,[CreatedBy]
			   ,[ModifyOnUtc]
			   ,[ModifiedBy]
			   ,[SubjectId]
			   ,[CompanyId])   
		 VALUES
			   (@UserName
			   ,@StatusId
			   ,GETUTCDATE()
			   ,@CreatedBy
			   ,GETUTCDATE()
			   ,@ModifiedBy
			   ,@SubjectId
			   ,@CompanyId)
			   
		SET @UserId=SCOPE_IDENTITY()
			   
		INSERT INTO [dbo].[UserRoles] 
			([UserName],
			[RoleID],
			[UserId])
		VALUES
			(@UserName,
			@RoleId,
			@UserId)

		COMMIT TRAN [Tran1]
	END TRY
	
	BEGIN CATCH
		ROLLBACK TRAN [Tran1]
	END CATCH  

END



GO
COMMIT
GO
