USE [ArubaRegistry]
go

set XACT_ABORT on
BEGIN TRANSACTION
go

declare @RoleID_Anonymous int = 1,
	@RoleID_Customer int = 2,
	@RoleID_CompanyAdmin int = 3,
	@RoleID_Operator int = 4,
	@RoleID_Billing int = 5,
	@RoleID_Commercial int = 6,
	@RoleID_LegalOffice int = 7,
	@RoleID_Technical int = 8,
	@RoleID_CustomerCare int = 9

exec AddRolePermission  'OperatorPermission', @RoleID_Operator
go

-- FIX INVALID REFERENCES FOR REENABLING FK
-- delete
-- from	UserRoles
-- where	RoleID not in (select RoleID from Roles)

delete
from	RolePermissions
where	RoleID not in (select RoleID from Roles)

delete
from	RolePermissions
where	PermissionID not in (select PermissionID from Permissions)

delete
from	OperationPermissions
where	PermissionID not in (select PermissionID from Permissions)

delete
from	OperationPermissions
where	OperationID not in (select OperationID from Operations)

-- REENABLING FK
ALTER TABLE OperationPermissions WITH CHECK CHECK CONSTRAINT FK_OperationPermissions_OperationPermissions
ALTER TABLE OperationPermissions WITH CHECK CHECK CONSTRAINT FK_OperationPermissions_Permissions

ALTER TABLE RolePermissions WITH CHECK CHECK CONSTRAINT FK_Role_RolePermissions
ALTER TABLE RolePermissions WITH CHECK CHECK CONSTRAINT FK_RolePermissions_Permissions
go

commit
