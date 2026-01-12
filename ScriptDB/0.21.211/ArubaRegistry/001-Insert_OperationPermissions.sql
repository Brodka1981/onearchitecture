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


@BlackListAdminPermission int = (select PermissionID from Permissions where Description = 'BlackListAdminPermission'),
@BlackListUserPermission int = (select PermissionID from Permissions where Description = 'BlackListUserPermission'),

@ExternalDocFlyPermission int = (select PermissionID from Permissions where Description = 'ExternalDocFlyPermission')



EXEC AddOperation 'SubConservation', 'GetConservationServicesDocFlyImportUser', @FullControl, @OperatorPermission
EXEC AddOperation 'SubConservation', 'LoginDocFlyUser', @FullControl, @OperatorPermission

--EXEC AddOperation 'SubConservation', 'USP_ExistsUser', @FullControl, @OperatorPermission

EXEC AddOperation 'SubConservation', 'SaveDocFlyImportSubConservationService', @FullControl, @OperatorPermission
EXEC AddOperation 'SubConservation', 'SaveDocFlyImportSubConservationService', @FullControl, @WriteCustomer

EXEC AddOperation 'SubConservation', 'GetArubaLogin', @FullControl, @OperatorPermission

EXEC AddOperation 'SubConservation', 'DisableSubConservationServicesDocFlyImport', @FullControl, @ExternalDocFlyPermission
EXEC AddOperation 'SubConservation', 'CreateSubConservationServicesDocFlyImport', @FullControl, @ExternalDocFlyPermission--
EXEC AddOperation 'SubConservation', 'HasOrderAssociateToSubConservationServicesDocFlyImport', @FullControl, @ExternalDocFlyPermission


GO

COMMIT
