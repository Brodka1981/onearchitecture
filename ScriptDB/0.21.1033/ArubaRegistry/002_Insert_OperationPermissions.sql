use [ArubaRegistry]

set XACT_ABORT on
BEGIN TRANSACTION
go

declare 
@FullControl			int =1,
@Common					int =2,
@WriteAuthentication	int =3,
@ReadGeneric			int =4,
@ReadContract			int =5,
@WriteContract			int =6,
@ReadCustomer			int =7,
@WriteCustomer			int =8,
@InsertCustomer			int =9,
@CustomerHints			int =10,
@ReadNotification		int =11,
@WriteNotification		int =12,
@Payment				int =13,
@ReadProduct			int =14,
@WriteProduct			int =15,
@WriteOrder				int =16,
@ReadOrder				int =17,
@ReadServiceContract	int =18,
@ReadDedicatedServer	int =19,
@Pec					int =20,
@ReadTermsConditions	int =21,
@WriteTermsConditions	int =22,
@OperatorPermission	int =23

declare @OperationID int

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetFiberServiceVoiceSummary')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'FiberService', 'GetFiberServiceVoiceSummary', @ReadCustomer, @FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'UpdateFiberServiceVoiceProvisioning')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'FiberService', 'UpdateFiberServiceVoiceProvisioning', @ReadCustomer,@FullControl,@WriteCustomer

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceDeactivate')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'FiberService', 'FiberServiceVoiceDeactivate', @ReadCustomer,@FullControl,@WriteCustomer

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceConfigureRouter')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'FiberService', 'FiberServiceVoiceConfigureRouter', @ReadCustomer,@FullControl,@WriteCustomer

commit
go