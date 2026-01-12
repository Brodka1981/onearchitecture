SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[ReverseDnsQueues]') AND Name = N'CreatedOnUtc')
BEGIN
	IF NOT EXISTS(SELECT * FROM sys.default_constraints WHERE parent_object_id = OBJECT_ID(N'[dbo].[ReverseDnsQueues]') AND Name = 'DELIVERY_ReverseDnsQueues_CreatedOnUtc_GETUTCDATE')
	BEGIN
		ALTER TABLE [dbo].[ReverseDnsQueues]
		ADD CONSTRAINT DELIVERY_ReverseDnsQueues_CreatedOnUtc_GETUTCDATE DEFAULT GETUTCDATE() for CreatedOnUtc
	END

	ALTER TABLE [dbo].[ReverseDnsQueues] ALTER COLUMN [CreatedOnUtc] DATETIME NOT NULL
END
GO

COMMIT
GO