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

EXEC AddOperation 'FiberService', 'GetAutoRenewInfo', @FullControl
EXEC AddOperation 'FormContacts', 'PostFormContact', @FullControl
EXEC AddOperation 'FiberService', 'ChangeActivationAppointmentDate', @WriteCustomer
EXEC AddOperation 'FiberService', 'ResumeActivation', @WriteCustomer
EXEC AddOperation 'CustomerAreaConnectivity', 'SendMigrationCode', @WriteCustomer
EXEC AddOperation 'CustomerAreaConnectivity', 'GetService', @FullControl

-- ConnectivityOFDeliveryNoticeSending
EXEC AddOperation 'OpenFiberDeliveryNotice', 'HealthCheck', @ConnectivityOFDeliveryNoticeSending

GO

COMMIT
GO