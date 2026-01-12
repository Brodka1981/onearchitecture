SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddRolePermission')
    DROP PROCEDURE dbo.[AddRolePermission]
GO

CREATE PROCEDURE [dbo].[AddRolePermission]
	
	 @PermissionDescription varchar(64)
	,@RoleID1 int = null
	,@RoleID2 int = null
	,@RoleID3 int = null
	,@RoleID4 int = null
	,@RoleID5 int = null
	
AS
BEGIN

	declare @RoleID int,
			@PermissionID int
	

	SET NOCOUNT ON;
	
	create table #roles (RoleID int null)
	insert into #roles values (@RoleID1)
	insert into #roles values (@RoleID2)
	insert into #roles values (@RoleID3)
	insert into #roles values (@RoleID4)
	insert into #roles values (@RoleID5)

	SELECT @PermissionID = permissionID
	FROM [Permissions] 
	WHERE [Description] = @PermissionDescription

	if @PermissionID is null begin
	print '  Insert Permission: ' + @PermissionDescription 
	insert into [Permissions] ([Description]) values (@PermissionDescription)
	set @PermissionID = scope_identity()
	end

	declare c cursor local static for
		select	RoleID		
		from	#roles
		where	RoleID is not null
	open c

	fetch next from c into @RoleID
	
	while @@fetch_status = 0 begin
	
		if not exists (select 1 from RolePermissions where RoleID =@RoleID and PermissionID = @PermissionID) 
		begin
			print '  Insert RolePermissions: ' + ' - ' + cast(@PermissionID as varchar) + ' - ' + cast(@RoleID as varchar)
			insert into RolePermissions (RoleID, PermissionID) values (@RoleID, @PermissionID)
		end

	fetch next from c into @RoleID
	
END
end
close c
deallocate c

drop table #roles



GO
COMMIT
GO
