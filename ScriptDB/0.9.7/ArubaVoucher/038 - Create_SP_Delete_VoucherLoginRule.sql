SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherLoginRule')
	DROP PROCEDURE dbo.Delete_VoucherLoginRule
GO

CREATE PROCEDURE [dbo].Delete_VoucherLoginRule
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherLoginRule
   where VoucherID = @VoucherID

  END

GO
COMMIT