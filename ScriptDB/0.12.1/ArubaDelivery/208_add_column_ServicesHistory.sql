SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE [ArubaDelivery]
GO

IF NOT EXISTS (select * from sys.columns where Name = N'ServiceDeliveryMessage' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD ServiceDeliveryMessage varchar(max)  NULL	
END
GO 

IF NOT EXISTS (select * from sys.columns where Name = N'ServiceDeliveryOnUtc' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD ServiceDeliveryOnUtc datetime  NULL	
END
GO 

IF NOT EXISTS (select * from sys.columns where Name = N'SuspendedOnUtc' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD SuspendedOnUtc datetime  NULL	
END
GO 

IF NOT EXISTS (select * from sys.columns where Name = N'ServiceDeliveryStatusID' and Object_ID = Object_ID(N'ServicesHistory'))
BEGIN
 	ALTER TABLE ServicesHistory
	ADD ServiceDeliveryStatusID int  NULL	
END
GO 

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ServicesHistory_ServiceDeliveryStatuses]') AND parent_object_id = OBJECT_ID(N'[dbo].[ServicesHistory]'))
	ALTER TABLE [dbo].[ServicesHistory]  WITH CHECK ADD  CONSTRAINT [FK_ServicesHistory_ServiceDeliveryStatuses] FOREIGN KEY([ServiceDeliveryStatusID]) REFERENCES [dbo].[ServiceDeliveryStatuses] ([ServiceDeliveryStatusID])
GO

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_ServicesHistory_ServiceDeliveryStatuses]') AND parent_object_id = OBJECT_ID(N'[dbo].[ServicesHistory]'))
	ALTER TABLE [dbo].[ServicesHistory] CHECK CONSTRAINT FK_ServicesHistory_ServiceDeliveryStatuses
GO

COMMIT
GO