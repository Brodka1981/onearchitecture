SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherUses')
	DROP PROCEDURE dbo.Select_VoucherUses
GO

CREATE PROCEDURE [dbo].Select_VoucherUses  
	@ID uniqueidentifier
AS 
  BEGIN	
   
	SELECT *
	  FROM [dbo].VoucherUse
	 WHERE ID = @ID

  END
GO

COMMIT