SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

-------------------------------------------------------------------------------------
----------------------- Insert Permissions ------------------------------------------
-------------------------------------------------------------------------------------

DECLARE @RoleID_CommContracts_Operator INT = (SELECT RoleID FROM Roles WHERE Description = 'CommContracts_Operator')
DECLARE @RoleID_CommContracts_Evasion INT = (SELECT RoleID FROM Roles WHERE Description = 'CommContracts_Evasion')
		
--Perm_CommContracts_ExpiringContracts
EXEC AddRolePermission  'Perm_CommContracts_ExpiringContracts', @RoleID_CommContracts_Operator, @RoleID_CommContracts_Evasion

--Perm_CommContracts_ExpiringResources
EXEC AddRolePermission  'Perm_CommContracts_ExpiringResources', @RoleID_CommContracts_Operator, @RoleID_CommContracts_Evasion



-------------------------------------------------------------------------------------
----------------------- Insert Operations -------------------------------------------
-------------------------------------------------------------------------------------

DECLARE @PermissionID_CommContracts_ExpiringContracts INT = (SELECT PermissionID FROM Permissions WHERE Description = 'Perm_CommContracts_ExpiringContracts')
DECLARE @PermissionID_CommContracts_ExpiringResources INT = (SELECT PermissionID FROM Permissions WHERE Description = 'Perm_CommContracts_ExpiringResources')

exec AddOperation 'FE', 'CommContracts_ExpiringContracts', 		@PermissionID_CommContracts_ExpiringContracts
exec AddOperation 'FE', 'CommContracts_ExpiringResources', 		@PermissionID_CommContracts_ExpiringResources

COMMIT