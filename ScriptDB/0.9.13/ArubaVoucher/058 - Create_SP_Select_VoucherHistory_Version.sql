SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherHistory')
	DROP PROCEDURE dbo.Select_VoucherHistory
GO

CREATE PROCEDURE [dbo].Select_VoucherHistory  
	@ID int
AS 
  BEGIN	
   
	SELECT *
	  FROM [dbo].VoucherHistory
	 WHERE VoucherID = @ID

  END
GO

COMMIT