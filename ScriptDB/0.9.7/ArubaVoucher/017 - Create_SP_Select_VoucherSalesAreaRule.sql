SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherSalesAreaRule')
	DROP PROCEDURE dbo.Select_VoucherSalesAreaRule
GO

CREATE PROCEDURE [dbo].Select_VoucherSalesAreaRule   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT   ID, VoucherID, CompanyCode, SalesAreaCode, Allow
	FROM dbo.VoucherSalesAreaRule   
	WHERE VoucherSalesAreaRule.VoucherID = @VoucherID    
   
  END
GO

COMMIT