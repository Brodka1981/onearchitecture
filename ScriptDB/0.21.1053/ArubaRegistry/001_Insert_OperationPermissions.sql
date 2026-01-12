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
@OperatorPermission		int =21,
@ReadTermsConditions	int =22,
@WriteTermsConditions	int =23


declare @OperationID int

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'UpdateFiberServiceVoiceProvisioning')
DELETE FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID
exec [dbo].AddOperation 'FiberService', 'UpdateFiberServiceVoiceProvisioning',@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceDeactivate')
DELETE FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID
exec [dbo].AddOperation 'FiberService', 'FiberServiceVoiceDeactivate', @FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceConfigureRouter')
DELETE FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID
exec [dbo].AddOperation 'FiberService', 'FiberServiceVoiceConfigureRouter', @FullControl

commit
go