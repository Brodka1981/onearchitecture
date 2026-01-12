SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherProductFamilyRule')
	DROP PROCEDURE dbo.Select_VoucherProductFamilyRule
GO

CREATE PROCEDURE [dbo].Select_VoucherProductFamilyRule   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT  ID, VoucherID, CompanyCode, ProductFamilyCode, Allow
	FROM dbo.VoucherProductFamilyRule 
	WHERE VoucherProductFamilyRule.VoucherID = @VoucherID    
   
  END
GO

COMMIT