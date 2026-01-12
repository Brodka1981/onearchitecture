USE [ArubaMessageBroker]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
SET QUOTED_IDENTIFIER ON
SET ARITHABORT ON
SET NUMERIC_ROUNDABORT OFF
SET CONCAT_NULL_YIELDS_NULL ON
SET ANSI_NULLS ON
SET ANSI_PADDING ON
SET ANSI_WARNINGS ON
COMMIT
BEGIN TRANSACTION
GO

if not exists(select * from sys.columns where Name = N'DeltaTryExecutionQuantity' and Object_ID = Object_ID(N'Scheduler'))
	ALTER TABLE dbo.Scheduler 
	ADD [DeltaTryExecutionQuantity] [int] NULL

if not exists(select * from sys.columns where Name = N'DeltaTryExecutionUM' and Object_ID = Object_ID(N'Scheduler'))
	ALTER TABLE dbo.Scheduler 
	ADD	[DeltaTryExecutionUM] char(2) NULL

if not exists(select * from sys.columns where Name = N'UM' and Object_ID = Object_ID(N'Scheduler') and max_length=2)
	ALTER TABLE dbo.Scheduler
	ALTER COLUMN UM char(2)

GO
COMMIT
GO