SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherUseItem')
	DROP PROCEDURE dbo.Insert_VoucherUseItem
GO

CREATE PROCEDURE [dbo].[Insert_VoucherUseItem] 
  @ID uniqueidentifier,
  @UseID uniqueidentifier,
  @OrderItemCode nvarchar(100),
  @ArticleCode nvarchar(100),
  @ProductFamilyCode nvarchar(100),
  @PurchaseTypeCode nvarchar(100),
  @IsPromotionalArticle bit,
  @Amount decimal(9, 2),
  @IVA decimal(9, 2),
  @DiscountAmount decimal(9, 2),
  @Applied bit
AS 
  BEGIN

   INSERT dbo.VoucherUseItem(
     dbo.VoucherUseItem.ID, 
     dbo.VoucherUseItem.UseID, 
     dbo.VoucherUseItem.OrderItemCode, 
     dbo.VoucherUseItem.ArticleCode, 
     dbo.VoucherUseItem.ProductFamilyCode, 
     dbo.VoucherUseItem.PurchaseTypeCode, 
     dbo.VoucherUseItem.IsPromotionalArticle,
     dbo.VoucherUseItem.Amount,
     dbo.VoucherUseItem.IVA,
     dbo.VoucherUseItem.DiscountAmount,
     dbo.VoucherUseItem.Applied)
     VALUES (
      @ID, 
      @UseID, 
      @OrderItemCode,
      @ArticleCode, 
      @ProductFamilyCode, 
      @PurchaseTypeCode, 
      @IsPromotionalArticle,
      @Amount,
      @IVA,
      @DiscountAmount,
      @Applied)

  END
GO



GO
COMMIT