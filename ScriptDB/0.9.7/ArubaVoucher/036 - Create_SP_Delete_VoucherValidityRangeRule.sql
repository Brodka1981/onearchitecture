SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherValidityRangeRule')
	DROP PROCEDURE dbo.Delete_VoucherValidityRangeRule
GO

CREATE PROCEDURE [dbo].Delete_VoucherValidityRangeRule
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherValidityRangeRule
   where VoucherID = @VoucherID

  END

GO
COMMIT