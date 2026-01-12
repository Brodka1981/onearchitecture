USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Insert_Voucher]    Script Date: 04/04/2016 11:01:01 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Insert_Voucher]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Insert_Voucher] AS' 
END
GO

ALTER PROCEDURE [dbo].[Insert_Voucher] 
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
  @ID int OUTPUT,
  @AllowOnlyMetadataRules bit = 0,
  @ApplyOnlyOnFirstDiscountable bit = 0
AS 
  BEGIN
			
	INSERT dbo.Voucher(
		dbo.Voucher.Version,
		dbo.Voucher.Code, 
		dbo.Voucher.Description,
		dbo.Voucher.ExternalCode,
		dbo.Voucher.VoucherCampaignID,
		dbo.Voucher.DiscountArticleCode, 
		dbo.Voucher.DiscountTypeID, 
		dbo.Voucher.DiscountValue, 
		dbo.Voucher.MaxDiscountTypeID, 
		dbo.Voucher.MaxDiscountValue, 
		dbo.Voucher.MaxDiscountThresholdActionID, 
		dbo.Voucher.MinDiscountedTypeID, 
		dbo.Voucher.MinDiscountedValue, 
		dbo.Voucher.MinDiscountedThresholdActionID, 
		dbo.Voucher.MaxNumberOfUses, 
		dbo.Voucher.SameLoginMaxNumberOfUses,
		dbo.Voucher.AllowOnlyValidRangeRules, 
		dbo.Voucher.AllowOnlyCompanyRules, 
		dbo.Voucher.AllowOnlyLoginRules, 
		dbo.Voucher.AllowOnlySalesAreaRules, 
		dbo.Voucher.AllowOnlyProductFamilyRules, 
		dbo.Voucher.AllowOnlyArticleRules, 
		dbo.Voucher.AllowOnlyPurchaseTypeRules,
		dbo.Voucher.AllowOnlyMetadataRules,
		dbo.Voucher.AllowPromotionalArticles,
		dbo.Voucher.CreatedOnUtc,
		dbo.Voucher.CreatedBy,
		dbo.ApplyOnlyOnFirstDiscountable
	   )
	   VALUES (
		1,
		@Code, 
		@Description,
		@ExternalCode,
		@VoucherCampaignID,
		@DiscountArticleCode, 
		@DiscountTypeID, 
		@DiscountValue, 
		@MaxDiscountTypeID, 
		@MaxDiscountValue, 
		@MaxDiscountThresholdActionID ,
		@MinDiscountedTypeID,
		@MinDiscountedValue,
		@MinDiscountedThresholdActionID ,
		@MaxNumberOfUses, 
		@SameLoginMaxNumberOfUses,
		@AllowOnlyValidRangeRules, 
		@AllowOnlyCompanyRules, 
		@AllowOnlyLoginRules, 
		@AllowOnlySalesAreaRules, 
		@AllowOnlyProductFamilyRules, 
		@AllowOnlyArticleRules, 
		@AllowOnlyPurchaseTypeRules,
		@AllowOnlyMetadataRules, 
		@AllowPromotionalArticles,
		@OnUtc,
		@By,
		@ApplyOnlyOnFirstDiscountable)
	SELECT @ID = scope_identity()
   
  END
GO


