SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

if not exists(select 1 from sys.columns where object_id = object_id('NotificationEvent') and name='OrderCode')
BEGIN 

	ALTER TABLE NotificationEvent ADD OrderCode nvarchar(100) NULL   

END
GO

COMMIT