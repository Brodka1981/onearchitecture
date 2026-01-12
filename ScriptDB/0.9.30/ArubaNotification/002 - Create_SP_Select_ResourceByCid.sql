SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_ResourceByCid')
	DROP PROCEDURE dbo.Select_ResourceByCid
GO

CREATE PROCEDURE [dbo].Select_ResourceByCid  
	@Cid nvarchar(50)
	
AS 
  BEGIN	
   
	SELECT  *
	FROM dbo.Resources   
	WHERE Resources.Cid = @Cid   
	
  END
GO

COMMIT