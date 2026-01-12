SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherLoginRule')
	DROP PROCEDURE dbo.Select_VoucherLoginRule
GO

CREATE PROCEDURE [dbo].Select_VoucherLoginRule   
	@VoucherID int
AS 
  BEGIN	
   
	SELECT  ID, VoucherID, CompanyCode, Username, Allow
	FROM dbo.VoucherLoginRule   
	WHERE VoucherLoginRule.VoucherID = @VoucherID    
   
  END
GO

COMMIT