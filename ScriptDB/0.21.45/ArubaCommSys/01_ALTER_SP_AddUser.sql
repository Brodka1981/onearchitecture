USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddUser')
	DROP PROCEDURE [dbo].[AddUser]
GO

CREATE PROCEDURE [dbo].[AddUser]
	@UserId INT,
	@UserName VARCHAR(50),
	@SubjectId INT,
	@StatusId INT,
	@CompanyId INT,
	@CreatedOnUtc DATETIME,
	@CreatedBy VARCHAR(64),
	@ModifyOnUtc DATETIME,
	@ModifiedBy VARCHAR(64),
	@UserDefined BIT = 0
AS
BEGIN
	IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @UserId)
	BEGIN
		INSERT INTO Users (UserId, Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, UserDefined) 
		VALUES (@UserId, @Username, @SubjectId, @StatusId, @CompanyId, @CreatedOnUtc, @CreatedBy, @ModifyOnUtc, @ModifiedBy, @UserDefined)
	END
END
GO
GO

COMMIT TRAN
