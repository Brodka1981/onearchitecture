SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'ReverseDnsQueues'
	AND COLUMN_NAME = 'ToInsert')
BEGIN
	
	ALTER TABLE [dbo].[ReverseDnsQueues] ADD 
		[ToInsert] [bit] NOT NULL CONSTRAINT [DF_ReverseDnsQueues_ToInsert] DEFAULT 0,
		[ModifiedOnUtc] [datetime] NULL

	ALTER TABLE [dbo].[ReverseDnsQueues] DROP CONSTRAINT [DF_ReverseDnsQueues_ToInsert]

END
GO


COMMIT
GO
