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
@OperatorPermission		INT = 23

DECLARE @OperationID INT

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceAddModules')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'FiberService', 'FiberServiceVoiceAddModules', @OperatorPermission,@FullControl,@WriteCustomer,@ReadCustomer

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceCreateMNUser')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'FiberService', 'FiberServiceVoiceCreateMNUser', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceNPForceActivation')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'FiberService', 'FiberServiceVoiceNPForceActivation', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceNPCancelActivation')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'FiberService', 'FiberServiceVoiceNPCancelActivation', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceStartDeactivation')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'FiberService', 'FiberServiceVoiceStartDeactivation', @OperatorPermission,@FullControl

-- SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceMNCallback')
-- IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
-- 	EXEC [dbo].AddOperation 'FiberService', 'FiberServiceVoiceMNCallback', @OperatorPermission,@FullControl

EXEC [dbo].AddOperation 'CustomerDocument', 'UploadCustomerDocumentFile', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'CustomerDocument' AND OperationName = 'ValidateCustomerDocumentFile')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'CustomerDocument', 'ValidateCustomerDocumentFile', @WriteCustomer,@OperatorPermission,@FullControl

COMMIT
GO
