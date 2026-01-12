SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@ESecurityAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission')

-- SPID API
EXEC AddOperation 'Spid', 'PostDeleteSpidServices', @ESecurityAdminPermission
EXEC AddOperation 'Spid', 'PostChangeSpidIdentificationType', @ESecurityAdminPermission

GO

COMMIT
