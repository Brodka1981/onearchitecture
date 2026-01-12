USE ArubaRegistry

BEGIN TRANSACTION

--Add RolePermission
DECLARE @AdminRole INT = (SELECT TOP 1 [RoleID] FROM [Roles] WHERE [Description] = 'CommContracts_Admin')
EXEC AddRolePermission 'Perm_CommContracts_ForceRenewOrders', @AdminRole

--Add Operation
DECLARE @Permission_CommContracts_ForceRenewOrders INT = (SELECT [PermissionID] FROM [Permissions] WHERE [Description] = 'Perm_CommContracts_ForceRenewOrders')
EXEC AddOperation 'FE', 'CommContracts_ForceRenew', @Permission_CommContracts_ForceRenewOrders

COMMIT