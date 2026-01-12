SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherPurchaseTypeRule')
	DROP PROCEDURE dbo.Delete_VoucherPurchaseTypeRule
GO

CREATE PROCEDURE [dbo].Delete_VoucherPurchaseTypeRule
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherPurchaseTypeRule
   where VoucherID = @VoucherID

  END

GO
COMMIT