use ArubaRegistry

begin tran

declare @CompanyId int = 1
declare @SubjectId int = 1
declare @UserStatusId int = 1
declare @InsModBy varchar(64) = 'system'

declare @RoleIDOperator int = (select RoleID from Roles where Description = 'Operator')

-------------------------------------------------------------------------------------
----------------------- Insert roles----- -------------------------------------------
-------------------------------------------------------------------------------------

declare @Role_CommContracts_Admin int

--CommContracts_Admin
SELECT @Role_CommContracts_Admin = [RoleID] FROM [Roles] WHERE Description = 'CommContracts_Admin'
if @Role_CommContracts_Admin is null
begin	
	insert into [Roles] (Description)
	values ('CommContracts_Admin')

	SELECT @Role_CommContracts_Admin = SCOPE_IDENTITY()
end

-------------------------------------------------------------------------------------
----------------------- Insert UserRoles --------------------------------------------
-------------------------------------------------------------------------------------

declare @User_CommContracts_Admin int
declare @User_CommContracts_Admin_UserName varchar(64) = 'op-admin@aruba.it'

--op-admin@aruba.it
SELECT @User_CommContracts_Admin = [UserId] FROM [Users] WHERE Username = @User_CommContracts_Admin_UserName and CompanyId = @CompanyId

-- Admin
if not exists (select * from UserRoles where RoleID = @Role_CommContracts_Admin and UserId = @User_CommContracts_Admin)
begin
	
	insert into UserRoles(Username,RoleID,UserId)
	values (@User_CommContracts_Admin_UserName,@Role_CommContracts_Admin,@User_CommContracts_Admin)
	
end

-------------------------------------------------------------------------------------
----------------------- Insert permissions-------------------------------------------
-------------------------------------------------------------------------------------

declare @Permission_CommContracts_OperatorManagement int

--Perm_CommContracts_OperatorManagement
SELECT @Permission_CommContracts_OperatorManagement = [PermissionID] FROM [Permissions] WHERE Description = 'Perm_CommContracts_OperatorManagement'
if @Permission_CommContracts_OperatorManagement is null
begin	
	insert into [Permissions] (Description)
	values ('Perm_CommContracts_OperatorManagement')

	SELECT @Permission_CommContracts_OperatorManagement = SCOPE_IDENTITY()
end

-------------------------------------------------------------------------------------
----------------------- Insert operations -------------------------------------------
-------------------------------------------------------------------------------------

exec AddOperation 'FE', 'CommContracts_ManageOperator', 		@Permission_CommContracts_OperatorManagement


-------------------------------------------------------------------------------------
----------------------- Insert RolePermissions --------------------------------------
-------------------------------------------------------------------------------------

-----------------------
------- Admin -------
-----------------------
--CommContracts_Ins
if not exists (select * from RolePermissions where RoleID = @Role_CommContracts_Admin and PermissionId = @Permission_CommContracts_OperatorManagement)
begin	
	insert into RolePermissions (RoleID,PermissionId)
	values (@Role_CommContracts_Admin,@Permission_CommContracts_OperatorManagement)	
end

commit