--server 95.110.150.220
SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl');

EXEC AddOperation 'FlexibleContracts', 'CreateFlexibleContract', @FullControl

EXEC AddOperation 'FlexibleContracts', 'GetFlexibleContracts', @FullControl

EXEC AddOperation 'FlexibleContracts', 'UpdateFlexibleContractStatus', @FullControl

GO

COMMIT