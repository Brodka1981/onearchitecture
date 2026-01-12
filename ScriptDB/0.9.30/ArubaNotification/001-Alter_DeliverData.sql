SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

if not exists(select 1 from sys.columns where object_id = object_id('DeliverData') and name='IsCopy')
BEGIN 

	ALTER TABLE DeliverData ADD IsCopy bit NULL   

END
GO

if not exists(select 1 from sys.columns where object_id = object_id('DeliverData') and name='LanguageID')
BEGIN 

	ALTER TABLE DeliverData ADD LanguageID int NOT NULL default 1  

END
GO

if not exists(select 1 from sys.columns where object_id = object_id('DeliverData') and name='Title')
BEGIN 

	ALTER TABLE DeliverData ADD Title nvarchar(1000) NULL

END
GO

if not exists(select 1 from sys.columns where object_id = object_id('DeliverData') and name='Content')
BEGIN 

	ALTER TABLE DeliverData ADD Content nvarchar(max) NULL

END
GO

COMMIT