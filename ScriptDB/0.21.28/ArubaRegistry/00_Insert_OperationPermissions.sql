SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@Common int = (select PermissionID from Permissions where Description = 'Common'),
@WriteAuthentication int = (select PermissionID from Permissions where Description = 'WriteAuthentication'),
@ReadGeneric int = (select PermissionID from Permissions where Description = 'ReadGeneric'),
@ReadContract int = (select PermissionID from Permissions where Description = 'ReadContract'),
@WriteContract int = (select PermissionID from Permissions where Description = 'WriteContract'),
@ReadCustomer int = (select PermissionID from Permissions where Description = 'ReadCustomer'),
@WriteCustomer int = (select PermissionID from Permissions where Description = 'WriteCustomer'),
@InsertCustomer int = (select PermissionID from Permissions where Description = 'InsertCustomer'),
@CustomerHints int = (select PermissionID from Permissions where Description = 'CustomerHints'),
@ReadNotification int = (select PermissionID from Permissions where Description = 'ReadNotification'),
@WriteNotification int = (select PermissionID from Permissions where Description = 'WriteNotification'),
@Payment int = (select PermissionID from Permissions where Description = 'Payment'),
@ReadProduct int = (select PermissionID from Permissions where Description = 'ReadProduct'),
@WriteProduct int = (select PermissionID from Permissions where Description = 'WriteProduct'),
@WriteOrder int = (select PermissionID from Permissions where Description = 'WriteOrder'),
@ReadOrder int = (select PermissionID from Permissions where Description = 'ReadOrder'),
@ReadServiceContract int = (select PermissionID from Permissions where Description = 'ReadServiceContract'),
@ReadDedicatedServer int = (select PermissionID from Permissions where Description = 'ReadDedicatedServer'),
@Pec int = (select PermissionID from Permissions where Description = 'Pec'),
@ReadTermsConditions int = (select PermissionID from Permissions where Description = 'ReadTermsConditions'),
@WriteTermsConditions int = (select PermissionID from Permissions where Description = 'WriteTermsConditions'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission'),
@ExportData int = (select PermissionID from Permissions where Description = 'ExportData'),
@DnsPermission int = (select PermissionID from Permissions where Description = 'DnsPermission'),


@InfrastructureAdminPermission int = (select PermissionID from Permissions where Description = 'InfrastructureAdminPermission')



EXEC AddOperation 'Operator', 'GetOperators', @InfrastructureAdminPermission
EXEC AddOperation 'Operator', 'GetOperatorSubjects', @InfrastructureAdminPermission
EXEC AddOperation 'Operator', 'PostOperator', @InfrastructureAdminPermission
EXEC AddOperation 'Operator', 'PutOperatorRoles', @InfrastructureAdminPermission
EXEC AddOperation 'Operator', 'PutOperatorStatus', @InfrastructureAdminPermission

EXEC AddOperation 'Permission', 'GetOperations', @InfrastructureAdminPermission
EXEC AddOperation 'Permission', 'GetPermissions', @InfrastructureAdminPermission
EXEC AddOperation 'Permission', 'GetRoles', @InfrastructureAdminPermission
EXEC AddOperation 'Permission', 'PostPermission', @InfrastructureAdminPermission
EXEC AddOperation 'Permission', 'PostRole', @InfrastructureAdminPermission
EXEC AddOperation 'Permission', 'PutPermission', @InfrastructureAdminPermission
EXEC AddOperation 'Permission', 'PutRole', @InfrastructureAdminPermission
EXEC AddOperation 'Permission', 'PutOperationPermissions', @InfrastructureAdminPermission

GO

COMMIT
