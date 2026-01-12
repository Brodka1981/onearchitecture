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
@OperatorPermission		int =23

declare @OperationID int

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetFilterData')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetFilterData', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetEntries')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetEntries', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetEntry', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'CreateEntry', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'UpdateEntry', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'DeleteEntry', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetMatchCriterias')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetMatchCriterias', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetMatchCriteria')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetMatchCriteria', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateMatchCriteria')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'CreateMatchCriteria', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateMatchCriteria')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'UpdateMatchCriteria', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteMatchCriteria')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'DeleteMatchCriteria', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplates')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetTemplates', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplate')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetTemplate', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateTemplate')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'CreateTemplate', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateTemplate')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'UpdateTemplate', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteTemplate')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'DeleteTemplate', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplateEntries')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetTemplateEntries', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplateEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetTemplateEntry', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateTemplateEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'CreateTemplateEntry', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateTemplateEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'UpdateTemplateEntry', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteTemplateEntry')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'DeleteTemplateEntry', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoices')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetInvoices', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoice')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetInvoice', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateInvoice')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'CreateInvoice', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateInvoice')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'UpdateInvoice', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteInvoice')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'DeleteInvoice', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'ValidateInvoiceFile')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'ValidateInvoiceFile', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoiceItems')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetInvoiceItems', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoiceExecutions')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'GetInvoiceExecutions', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'EnqueueInvoiceReconciliationSchedule')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'EnqueueInvoiceReconciliationSchedule', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CancelInvoiceReconciliationSchedule')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'CancelInvoiceReconciliationSchedule', @OperatorPermission,@FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'ExportInvoiceItems')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'PassiveInvoice', 'ExportInvoiceItems', @OperatorPermission,@FullControl

commit
go
