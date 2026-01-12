use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetFilterData')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'GetFilterData')
	
IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetEligibleFiberServices')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'GetEligibleFiberServices')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'ExportEligibleFiberServices')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'ExportEligibleFiberServices')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetMigrationLists')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'GetMigrationLists')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetMigrationList')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'GetMigrationList')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetMigrationLines')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'GetMigrationLines')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'GetFiberServiceMigrations')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'GetFiberServiceMigrations')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'ValidateImportCsv')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'ValidateImportCsv')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'CreateMigrationList')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'CreateMigrationList')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'StartMigration')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'StartMigration')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'DeleteMigrationList')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'DeleteMigrationList')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'MigrationKit' AND OperationName = 'ExportMigrationListStatus')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('MigrationKit', 'ExportMigrationListStatus')

GO