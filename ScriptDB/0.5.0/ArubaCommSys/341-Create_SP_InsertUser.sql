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
	@UserId int,
	@StatusId int,
	@CreatedBy varchar(64),
	@ModifiedBy varchar(64),
	@CompanyId int,
	@UserName nvarchar(50),
	@RoleId int,
	@SubjectId int
AS
BEGIN

		INSERT INTO [dbo].[Users] 
			   ([UserId]
			   ,[Username]
			   ,[StatusId]
			   ,[CreatedOnUtc]
			   ,[CreatedBy]
			   ,[ModifyOnUtc]
			   ,[ModifiedBy]
			   ,[SubjectId]
			   ,[CompanyId])   
		 VALUES
			   (@UserId 
			   ,@UserName
			   ,@StatusId
			   ,GETUTCDATE()
			   ,@CreatedBy
			   ,GETUTCDATE()
			   ,@ModifiedBy
			   ,@SubjectId
			   ,@CompanyId)
END





GO
COMMIT
GO
