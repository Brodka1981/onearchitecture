SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherPurchaseTypeRule')
	DROP PROCEDURE dbo.Insert_VoucherPurchaseTypeRule
GO

CREATE PROCEDURE [dbo].[Insert_VoucherPurchaseTypeRule] 
  @VoucherID int,
  @PurchaseTypeCode nvarchar(100),
  @Allow bit,
  @ID int OUTPUT
AS 
  BEGIN

   INSERT dbo.VoucherPurchaseTypeRule(dbo.VoucherPurchaseTypeRule.VoucherID, dbo.VoucherPurchaseTypeRule.PurchaseTypeCode, dbo.VoucherPurchaseTypeRule.Allow)
     VALUES (@VoucherID, @PurchaseTypeCode, @Allow)

   SELECT @ID = scope_identity()

  END
GO



GO
COMMIT