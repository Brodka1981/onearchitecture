USE [ArubaRegistry]

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

declare 
@FullControl			int = 1,
@Common					int = 2,
@WriteAuthentication	int = 3,
@ReadGeneric			int = 4,
@ReadContract			int = 5,
@WriteContract			int = 6,
@ReadCustomer			int = 7,
@WriteCustomer			int = 8,
@InsertCustomer			int = 9,
@CustomerHints			int = 10,
@ReadNotification		int = 11,
@WriteNotification		int = 12,
@Payment				int = 13,
@ReadProduct			int = 14,
@WriteProduct			int = 15,
@WriteOrder				int = 16,
@ReadOrder				int = 17,
@ReadServiceContract	int = 18,
@ReadDedicatedServer	int = 19,
@Pec					int = 20,
@ReadTermsConditions	int = 21,
@WriteTermsConditions	int = 22,
@OperatorPermission		int = 23

declare @OperationID int

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'AGCOM' AND OperationName = 'GetNotificationsInfoByYear')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'AGCOM', 'GetNotificationsInfoByYear', @OperatorPermission, @FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'AGCOM' AND OperationName = 'ExportComplianceCommunications')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'AGCOM', 'ExportComplianceCommunications', @OperatorPermission, @FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'AGCOM' AND OperationName = 'SendNotifications')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'AGCOM', 'SendNotifications', @OperatorPermission, @FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'AGCOM' AND OperationName = 'SendNotificationsProcessingError')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'AGCOM', 'SendNotificationsProcessingError', @OperatorPermission, @FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'AGCOM' AND OperationName = 'SendNotificationsSendingError')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'AGCOM', 'SendNotificationsSendingError', @OperatorPermission, @FullControl
	
GO
COMMIT