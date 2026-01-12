SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherSalesAreaRule')
	DROP PROCEDURE dbo.Delete_VoucherSalesAreaRule
GO

CREATE PROCEDURE [dbo].Delete_VoucherSalesAreaRule
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherSalesAreaRule
   where VoucherID = @VoucherID

  END

GO
COMMIT