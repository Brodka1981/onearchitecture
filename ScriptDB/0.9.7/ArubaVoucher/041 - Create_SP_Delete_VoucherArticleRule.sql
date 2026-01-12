SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Delete_VoucherArticleRule')
	DROP PROCEDURE dbo.Delete_VoucherArticleRule
GO

CREATE PROCEDURE [dbo].Delete_VoucherArticleRule
  @VoucherID int
AS 
  BEGIN

   delete dbo.VoucherArticleRule
   where VoucherID = @VoucherID

  END

GO
COMMIT