USE [ArubaRegistry]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOperationsAndRoles')
	DROP PROCEDURE [dbo].[GetOperationsAndRoles]
GO

CREATE PROCEDURE [dbo].[GetOperationsAndRoles]
AS
BEGIN
	
	select	distinct 
		Operations.OperationID,
		Operations.ServiceName,
		Operations.OperationName,

		Roles.RoleID,
		Roles.Description

	from	Operations
		inner join OperationPermissions
			on OperationPermissions.OperationID = Operations.OperationID
		inner join Permissions
			on Permissions.PermissionID = OperationPermissions.PermissionID
		inner join RolePermissions
			on RolePermissions.PermissionID = Permissions.PermissionID
		inner join Roles
			on Roles.RoleID = RolePermissions.RoleID

	order by Operations.ServiceName, Operations.OperationName, Roles.Description
	

END
GO

COMMIT TRAN
GO
