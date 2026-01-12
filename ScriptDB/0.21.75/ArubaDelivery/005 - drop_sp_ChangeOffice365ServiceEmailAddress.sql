SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

USE [ArubaDelivery]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeOffice365ServiceEmailAddress')
   DROP PROCEDURE [dbo].[ChangeOffice365ServiceEmailAddress]
GO

COMMIT
GO