SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherCompanyRule')
	DROP PROCEDURE dbo.Delete_VoucherCompanyRule
GO

CREATE PROCEDURE [dbo].Delete_VoucherCompanyRule
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherCompanyRule
   where VoucherID = @VoucherID

  END

GO
COMMIT