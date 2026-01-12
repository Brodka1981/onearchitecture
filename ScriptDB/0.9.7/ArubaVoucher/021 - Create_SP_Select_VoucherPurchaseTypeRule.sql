SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherPurchaseTypeRule')
	DROP PROCEDURE dbo.Select_VoucherPurchaseTypeRule
GO

CREATE PROCEDURE [dbo].Select_VoucherPurchaseTypeRule   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT ID, VoucherID, PurchaseTypeCode, Allow  
	FROM dbo.VoucherPurchaseTypeRule   
	WHERE VoucherPurchaseTypeRule.VoucherID = @VoucherID    
   
  END
GO

COMMIT