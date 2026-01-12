USE [ArubaVoucher]
GO
/****** Object:  StoredProcedure [dbo].[Select_VoucherUsesByItemCode]    Script Date: 07/09/2015 11:19:54 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_VoucherUsesByItemCode')
  DROP PROCEDURE dbo.Select_VoucherUsesByItemCode
GO

CREATE PROCEDURE [dbo].[Select_VoucherUsesByItemCode]  
        @CompanyCode nvarchar(100),
        @OrderCode nvarchar(100),
        @OrderItemCode nvarchar(100)
AS 
  BEGIN 
   
        SELECT  v.ID,
                v.Code,
                v.DiscountTypeID,
                v.DiscountValue,
                u.VoucherID,
                u.VoucherVersion,
                u.CompanyCode,
                u.Username,
                u.SalesAreaCode,
                u.OrderCode,
                u.UsedOnUtc,
                i.UseID,
                i.ArticleCode,
                i.ProductFamilyCode,
                i.PurchaseTypeCode,
                i.IsPromotionalArticle,
                i.Amount,
                i.IVA,
                i.DiscountAmount,
                i.Applied,
                i.OrderItemCode
          FROM [dbo].VoucherUse u
          JOIN [dbo].VoucherUseItem as i On u.ID = i.UseID
          JOIN [dbo].Voucher v on u.VoucherID = v.ID and u.VoucherVersion = v.Version
         WHERE u.CompanyCode = @CompanyCode
           AND u.OrderCode = @OrderCode
           AND i.OrderItemCode = @OrderItemCode
        UNION 
        SELECT  v.ID,
                v.VoucherCode,
                v.VoucherDiscountTypeID,
                v.VoucherDiscountValue,
                u.VoucherID,
                u.VoucherVersion,
                u.CompanyCode,
                u.Username,
                u.SalesAreaCode,
                u.OrderCode,
                u.UsedOnUtc,
                i.UseID,
                i.ArticleCode,
                i.ProductFamilyCode,
                i.PurchaseTypeCode,
                i.IsPromotionalArticle,
                i.Amount,
                i.IVA,
                i.DiscountAmount,
                i.Applied,
                i.OrderItemCode
          FROM [dbo].VoucherUse u
          JOIN [dbo].VoucherUseItem as i On u.ID = i.UseID
          JOIN [dbo].VoucherHistory v on u.VoucherID = v.VoucherID and u.VoucherVersion = v.VoucherVersion
         WHERE u.CompanyCode = @CompanyCode
           AND u.OrderCode = @OrderCode
           AND i.OrderItemCode = @OrderItemCode
  END
