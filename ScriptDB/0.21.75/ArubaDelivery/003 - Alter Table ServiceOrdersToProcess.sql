SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO


IF EXISTS(SELECT 1 FROM sys.Objects WHERE Object_id = OBJECT_ID(N'dbo.ServiceOrdersToProcess') AND Type = N'U')
BEGIN

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'LastPeekedOn' AND Object_ID = OBJECT_ID(N'dbo.ServiceOrdersToProcess'))
	BEGIN
		ALTER TABLE [dbo].[ServiceOrdersToProcess] ADD [LastPeekedOn] DATETIME NULL
	END

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'PeekedRetries' AND Object_ID = OBJECT_ID(N'dbo.ServiceOrdersToProcess'))
	BEGIN
		ALTER TABLE [dbo].[ServiceOrdersToProcess] ADD [PeekedRetries] INT NOT NULL CONSTRAINT [DF_ServiceOrdersToProcess_PeekedRetries] DEFAULT 0
	END

	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'FailedRetries' AND Object_ID = OBJECT_ID(N'dbo.ServiceOrdersToProcess'))
	BEGIN
		ALTER TABLE [dbo].[ServiceOrdersToProcess] ADD [FailedRetries] INT NOT NULL CONSTRAINT [DF_ServiceOrdersToProcess_FailedRetries] DEFAULT 0
	END
	
	IF NOT EXISTS(SELECT * FROM sys.columns WHERE Name = N'Success' AND Object_ID = OBJECT_ID(N'dbo.ServiceOrdersToProcess'))
	BEGIN
		ALTER TABLE [dbo].[ServiceOrdersToProcess] ADD [Success] bit NULL
	END
END
GO


COMMIT
GO
