USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Infrastructure_AddUser')
	DROP PROCEDURE [dbo].[Infrastructure_AddUser]
GO

CREATE PROCEDURE [dbo].[Infrastructure_AddUser]
	@UserName VARCHAR(50),
	@SubjectId INT,
	@CreatedBy VARCHAR(64),
	@CreatedOnUtc DATETIME,
	@UserId INT OUTPUT
AS
BEGIN
	DECLARE @uid INT = NULL, @stid INT = NULL
	SELECT @uid = UserId, @stid = StatusId FROM Users WHERE Username = @UserName

	IF (@uid IS NOT NULL AND @stid != 99 /* Deleted */)
	BEGIN
		RAISERROR('VLD_OPERATOR_USER_ALREADY_EXISTS|User already exists.', 16, 1);
		RETURN;
	END

	if(@uid IS NULL)
	BEGIN
		INSERT INTO [dbo].[Users]
			   ([Username]
			   ,[SubjectId]
			   ,[StatusId]
			   ,[CompanyId]
			   ,[CreatedOnUtc]
			   ,[CreatedBy]
			   ,[ModifyOnUtc]
			   ,[ModifiedBy]
			   ,[UserDefined])
		 VALUES
			   (@UserName
			   ,@SubjectId
			   ,1 /* Active */
			   ,@SubjectId /* CompanyId coincide con il SubjectId */
			   ,@CreatedOnUtc
			   ,@CreatedBy
			   ,@CreatedOnUtc
			   ,@CreatedBy
			   ,1)

		SELECT @UserId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		UPDATE [dbo].[Users]
		   SET [SubjectId] = @SubjectId
			  ,[StatusId] = 1 /* Active */
			  ,[CompanyId] = @SubjectId
			  ,[CreatedOnUtc] = @CreatedOnUtc
			  ,[CreatedBy] = @CreatedBy
			  ,[ModifyOnUtc] = @CreatedOnUtc
			  ,[ModifiedBy] = @CreatedBy
			  ,[UserDefined] = 1
		 WHERE UserId = @uid

		 SET @UserId = @uid;
	END
END
GO

COMMIT TRAN
