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

EXEC AddOperation 'ServiceExpiry', 'GetConfigurations', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'GetConfigurationDetails', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PostConfiguration', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PutConfiguration', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'DeleteConfiguration', @InfrastructureAdminPermission

EXEC AddOperation 'ServiceExpiry', 'GetAvailableLanguages', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'GetAvailableLanguageDetails', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PostAvailableLanguage', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PutAvailableLanguage', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'DeleteAvailableLanguage', @InfrastructureAdminPermission

EXEC AddOperation 'ServiceExpiry', 'GetChannels', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'GetChannelDetails', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PostChannel', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PutChannel', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'DeleteChannel', @InfrastructureAdminPermission

EXEC AddOperation 'ServiceExpiry', 'GetWindows', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'GetWindowDetails', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PostWindow', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PutWindow', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'DeleteWindow', @InfrastructureAdminPermission

EXEC AddOperation 'ServiceExpiry', 'GetChannelRecipients', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'GetChannelRecipientDetails', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PostChannelRecipient', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'PutChannelRecipient', @InfrastructureAdminPermission
EXEC AddOperation 'ServiceExpiry', 'DeleteChannelRecipient', @InfrastructureAdminPermission

EXEC AddOperation 'ServiceExpiry', 'GetNotificationsSent', @InfrastructureAdminPermission


go
 
commit