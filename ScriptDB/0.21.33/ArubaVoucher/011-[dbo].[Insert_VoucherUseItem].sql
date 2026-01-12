USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Insert_VoucherUseItem]    Script Date: 23/03/2016 09:14:31 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Insert_VoucherUseItem]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Insert_VoucherUseItem] AS' 
END
GO


ALTER PROCEDURE [dbo].[Insert_VoucherUseItem] 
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
  @Applied bit,
  @MetadataItemsJSON varchar(max)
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
     dbo.VoucherUseItem.Applied,
	 dbo.MetadataItemsJSON)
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
      @Applied,
	  @MetadataItemsJSON)

  END

GO


