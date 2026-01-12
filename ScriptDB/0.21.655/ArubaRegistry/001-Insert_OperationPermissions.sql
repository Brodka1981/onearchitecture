SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE
@FullControl					int = (select PermissionID from Permissions where Description = 'FullControl'),
@OperatorPermission				int = (select PermissionID from Permissions where Description = 'OperatorPermission')
	
EXEC AddOperation 'CommercialContract', 'GetCommercialContractMetadataConfiguration', @FullControl, @OperatorPermission

GO

COMMIT 