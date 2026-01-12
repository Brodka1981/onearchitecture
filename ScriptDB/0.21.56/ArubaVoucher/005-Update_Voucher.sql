USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Update_Voucher]    Script Date: 28/06/2016 15:06:56 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Update_Voucher]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Update_Voucher] AS' 
END
GO



ALTER PROCEDURE [dbo].[Update_Voucher] 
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
  @ID int,
  @ApplyOnlyOnFirstDiscountable bit = 0 ,
  @AllowOnlyMetadataRules bit = 0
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
		dbo.Voucher.AllowOnlyMetadataRules= @AllowOnlyMetadataRules,
		dbo.Voucher.AllowPromotionalArticles= @AllowPromotionalArticles,
		dbo.Voucher.ModifiedOnUtc = @OnUtc,
		dbo.Voucher.ModifiedBy  = @By,
		dbo.Voucher.ApplyOnlyOnFirstDiscountable = @ApplyOnlyOnFirstDiscountable
		where dbo.Voucher.ID = @ID
	
  END


GO


