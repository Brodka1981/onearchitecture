SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherLoginUseCount')
	DROP PROCEDURE dbo.Select_VoucherLoginUseCount
GO

CREATE PROCEDURE [dbo].Select_VoucherLoginUseCount
	@VoucherID int,
	@CompanyCode varchar(100),
	@Username varchar(100)
AS 
  BEGIN	
   
	SELECT ID, VoucherID, Username, CurrentNumberOfUses  
	FROM dbo.VoucherLoginUseCount   
	WHERE VoucherLoginUseCount.VoucherID = @VoucherID 
	and    VoucherLoginUseCount.Username = @Username 
	and VoucherLoginUseCount.CompanyCode = @CompanyCode
   
  END
GO

COMMIT