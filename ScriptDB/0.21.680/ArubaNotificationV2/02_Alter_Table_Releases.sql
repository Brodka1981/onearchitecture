SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'Releases'
	AND COLUMN_NAME = 'ReleaseNumber')
BEGIN

	ALTER TABLE [dbo].[Releases] ADD [ReleaseCode] [VARCHAR] (50) NULL;
	ALTER TABLE [dbo].[Releases] DROP COLUMN [ReleaseNumber];

	EXEC('UPDATE [Releases]
	   SET [ReleaseCode] = CAST([TestQueue] As VARCHAR(50))');

	ALTER TABLE [dbo].[Releases]
		DROP COLUMN [TestQueue];
END
GO

COMMIT
GO
