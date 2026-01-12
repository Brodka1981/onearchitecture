USE [ArubaRegistry]
GO

declare @UserName nvarchar(50) = 'admin-newcmp@aruba.it'
declare @RoleId int
declare @UserId int

select @RoleId = RoleId from Roles where Description = 'CompanyAdmin'
select @UserId = UserId from [Users] where [Username] = @UserName

if @UserId is null
BEGIN

	INSERT INTO [dbo].[Users]
           ([Username],[SubjectId],[StatusId],[CompanyId],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[UserDefined])
     VALUES
           (@UserName,1,1,1,GETUTCDATE(),'system',GETUTCDATE(),'system',0)

	SET @UserId = SCOPE_IDENTITY();
END

if not exists (select 1 from UserRoles where UserId = @UserId and RoleID = @RoleId)
BEGIN

	INSERT INTO [dbo].[UserRoles]
           ([Username],[RoleID],[UserId])
     VALUES
           (@UserName,@RoleId,@UserId)

END

if not exists (select * from ArubaCommSys..Users where username=@UserName)
BEGIN

	INSERT INTO ArubaCommSys..Users
		([UserId],[Username],[SubjectId],[StatusId],[CompanyId],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[UserDefined])
	select * 
	  from Users 
	 where username=@UserName

END
