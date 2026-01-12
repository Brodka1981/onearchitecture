SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherCompanyRule')
	DROP PROCEDURE dbo.Select_VoucherCompanyRule
GO

CREATE PROCEDURE [dbo].Select_VoucherCompanyRule   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT  ID, VoucherID, CompanyCode, Allow
	FROM dbo.VoucherCompanyRule   
	WHERE VoucherCompanyRule.VoucherID = @VoucherID    
   
  END
GO

COMMIT