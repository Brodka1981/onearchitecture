SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherValidityRangeRule')
	DROP PROCEDURE dbo.Select_VoucherValidityRangeRule
GO

CREATE PROCEDURE [dbo].[Select_VoucherValidityRangeRule]   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT ID, VoucherID, ValidityBeginUtc, ValidityEndUtc, Allow
	FROM dbo.VoucherValidityRangeRule
	WHERE VoucherValidityRangeRule.VoucherID = @VoucherID    
   
  END
GO

COMMIT