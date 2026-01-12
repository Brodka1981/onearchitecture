SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE
@CustAreaPecAdminPermission int = (select PermissionID from Permissions where Description = 'CustAreaPecAdminPermission')

EXEC AddOperation 'Spid', 'PostDeleteSpidServices', @CustAreaPecAdminPermission

GO

COMMIT