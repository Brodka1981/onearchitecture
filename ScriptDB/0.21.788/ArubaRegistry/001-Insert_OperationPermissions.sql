USE [ArubaRegistry]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

DECLARE 
@FullControl			INT = 1,
@Common					INT = 2,
@WriteAuthentication	INT = 3,
@ReadGeneric			INT = 4,
@ReadContract			INT = 5,
@WriteContract			INT = 6,
@ReadCustomer			INT = 7,
@WriteCustomer			INT = 8,
@InsertCustomer			INT = 9,
@CustomerHints			INT = 10,
@ReadNotification		INT = 11,
@WriteNotification		INT = 12,
@Payment				INT = 13,
@ReadProduct			INT = 14,
@WriteProduct			INT = 15,
@WriteOrder				INT = 16,
@ReadOrder				INT = 17,
@ReadServiceContract	INT = 18,
@ReadDedicatedServer	INT = 19,
@Pec					INT = 20,
@ReadTermsConditions	INT = 21,
@WriteTermsConditions	INT = 22,
@OperatorPermission	    INT = 23,
@ConnectivityOFDeliveryNoticeSending	    INT = (SELECT PermissionID FROM [Permissions] WHERE [Description] = 'ConnectivityOFDeliveryNoticeSending')

-- ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberIncomingMigrationNotice', 'PostCompletionOrder', @ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberIncomingMigrationNotice', 'PostReschedule', @ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberIncomingMigrationNotice', 'PostStatusUpdate', @ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberIncomingMigrationNotice', 'PostWhsEvent', @ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberIncomingMigrationNotice', 'PostOlo2oloEvent', @ConnectivityOFDeliveryNoticeSending

EXEC AddOperation 'OpenFiberOutgoingMigrationNotice', 'PostCheckSession', @ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberOutgoingMigrationNotice', 'PostWhsEvent', @ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberOutgoingMigrationNotice', 'PostOlo2oloEvent', @ConnectivityOFDeliveryNoticeSending  

-- FiberMigrationController
EXEC AddOperation 'FiberMigration', 'GetMigrations', @FullControl
exec AddOperation 'FiberMigration', 'StartIncomingMigration', @FullControl
exec AddOperation 'FiberMigration', 'ResolveOutgoingMigrationSessionCodeCheck', @FullControl
exec AddOperation 'FiberMigration', 'ResolveOutgoingMigrationManagementCheck', @FullControl
exec AddOperation 'FiberMigration', 'CancelIncomingMigration', @FullControl
EXEC AddOperation 'FiberMigration', 'GetMigrationCodeInfo', @ReadCustomer
EXEC AddOperation 'FiberMigration', 'GetIncomingMigrationOlo2OloInfo', @FullControl
EXEC AddOperation 'FiberMigration', 'GetOutgoingMigrationOlo2OloInfo', @FullControl

GO

COMMIT
GO