SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@CustAreaPecAdminPermission int = (select PermissionID from Permissions where Description = 'CustAreaPecAdminPermission')

-- SPID API
EXEC AddOperation 'Spid', 'GetSpidServiceStatus', @CustAreaPecAdminPermission

GO

COMMIT
