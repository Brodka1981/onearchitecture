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

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetFilterData')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'GetFilterData', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetEligibleFiberServices')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'GetEligibleFiberServices', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'ExportEligibleFiberServices')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'ExportEligibleFiberServices', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetMigrationLists')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'GetMigrationLists', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetMigrationList')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'GetMigrationList', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetMigrationLines')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'GetMigrationLines', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetFiberServiceMigrations')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'GetFiberServiceMigrations', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'ValidateImportCsv')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'ValidateImportCsv', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'CreateMigrationList')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'CreateMigrationList', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'StartMigration')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'StartMigration', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'DeleteMigrationList')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'DeleteMigrationList', @OperatorPermission,@FullControl

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'ExportMigrationListStatus')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	exec [dbo].AddOperation 'MigrationKit', 'ExportMigrationListStatus', @OperatorPermission,@FullControl

commit
go