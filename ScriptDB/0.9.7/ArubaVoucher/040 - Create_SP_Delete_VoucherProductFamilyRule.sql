SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherProductFamilyRule')
	DROP PROCEDURE dbo.Delete_VoucherProductFamilyRule
GO

CREATE PROCEDURE [dbo].Delete_VoucherProductFamilyRule
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherProductFamilyRule
   where VoucherID = @VoucherID

  END

GO
COMMIT