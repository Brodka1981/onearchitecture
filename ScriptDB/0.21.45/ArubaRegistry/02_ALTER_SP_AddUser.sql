USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddUser')
	DROP PROCEDURE [dbo].[AddUser]
GO

CREATE PROCEDURE [dbo].[AddUser]
	@UserName VARCHAR(50),
	@SubjectId INT,
	@StatusId INT, 
	@CompanyId INT, 
	@CreatedOnUtc DATETIME, 
	@CreatedBy VARCHAR(64), 
	@ModifyOnUtc DATETIME, 
	@ModifiedBy VARCHAR(64),
	@UserDefined BIT = 0,
	@UserId INT OUTPUT
AS
BEGIN
	IF NOT EXISTS(SELECT 1 FROM Users WHERE Username = @UserName)
	BEGIN
		INSERT INTO Users (Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, UserDefined) 
		VALUES (@Username, @SubjectId, @StatusId, @CompanyId, @CreatedOnUtc, @CreatedBy, @ModifyOnUtc, @ModifiedBy, @UserDefined)
		
		SELECT @UserId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SELECT @UserId = UserId FROM Users WHERE Username = @UserName
	END
END
GO

COMMIT TRAN
