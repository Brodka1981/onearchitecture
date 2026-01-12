USE [ArubaVoucher]
GO
/****** Object:  StoredProcedure [dbo].[Update_Voucher]    Script Date: 06/19/2015 10:39:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Update_Voucher')
	DROP PROCEDURE dbo.Update_Voucher
GO

CREATE PROCEDURE [dbo].[Update_Voucher] 
  @Code nvarchar(100),
  @Description nvarchar(2000),
  @ExternalCode nvarchar(100),
  @VoucherCampaignID int,
  @DiscountArticleCode nvarchar(100),
  @DiscountTypeID int,
  @DiscountValue decimal(9, 2),
  @MaxDiscountTypeID int,
  @MaxDiscountValue decimal(9, 2),
  @MaxDiscountThresholdActionID int,
  @MinDiscountedTypeID int,
  @MinDiscountedValue decimal(9, 2),
  @MinDiscountedThresholdActionID int,
  @SameLoginMaxNumberOfUses int,
  @MaxNumberOfUses int,
  @AllowOnlyValidRangeRules bit,
  @AllowOnlyCompanyRules bit,
  @AllowOnlyLoginRules bit,
  @AllowOnlySalesAreaRules bit,
  @AllowOnlyProductFamilyRules bit,
  @AllowOnlyArticleRules bit,
  @AllowOnlyPurchaseTypeRules bit,
  @AllowPromotionalArticles bit,
  @OnUtc datetime,
  @By nvarchar(100),
  @ID int
AS 
  BEGIN
		
	update dbo.Voucher
	set dbo.Voucher.Version = dbo.Voucher.Version + 1,
		dbo.Voucher.Code = @Code,
		dbo.Voucher.Description = @Description,
		dbo.Voucher.ExternalCode = @ExternalCode,
		dbo.Voucher.VoucherCampaignID = @VoucherCampaignID,
		dbo.Voucher.DiscountArticleCode = @DiscountArticleCode,
		dbo.Voucher.DiscountTypeID= @DiscountTypeID,
		dbo.Voucher.DiscountValue= @DiscountValue,
		dbo.Voucher.MaxDiscountTypeID= @MaxDiscountTypeID,
		dbo.Voucher.MaxDiscountValue= @MaxDiscountValue,
		dbo.Voucher.MaxDiscountThresholdActionID= @MaxDiscountThresholdActionID,
		dbo.Voucher.MinDiscountedTypeID= @MinDiscountedTypeID,
		dbo.Voucher.MinDiscountedValue= @MinDiscountedValue,
		dbo.Voucher.MinDiscountedThresholdActionID= @MinDiscountedThresholdActionID,
		dbo.Voucher.MaxNumberOfUses= @MaxNumberOfUses,
		dbo.Voucher.SameLoginMaxNumberOfUses= @SameLoginMaxNumberOfUses,
		dbo.Voucher.AllowOnlyValidRangeRules= @AllowOnlyValidRangeRules,
		dbo.Voucher.AllowOnlyCompanyRules= @AllowOnlyCompanyRules, 
		dbo.Voucher.AllowOnlyLoginRules= @AllowOnlyLoginRules, 
		dbo.Voucher.AllowOnlySalesAreaRules= @AllowOnlySalesAreaRules, 
		dbo.Voucher.AllowOnlyProductFamilyRules= @AllowOnlyProductFamilyRules,
		dbo.Voucher.AllowOnlyArticleRules= @AllowOnlyArticleRules, 
		dbo.Voucher.AllowOnlyPurchaseTypeRules= @AllowOnlyPurchaseTypeRules,
		dbo.Voucher.AllowPromotionalArticles= @AllowPromotionalArticles,
		dbo.Voucher.ModifiedOnUtc = @OnUtc,
		dbo.Voucher.ModifiedBy  = @By
		where dbo.Voucher.ID = @ID
	
  END
