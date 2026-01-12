SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_Voucher')
	DROP PROCEDURE dbo.Insert_Voucher
GO


CREATE PROCEDURE [dbo].Insert_Voucher 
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
  @ID int OUTPUT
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
		dbo.Voucher.AllowPromotionalArticles,
		dbo.Voucher.CreatedOnUtc,
		dbo.Voucher.CreatedBy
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
		@AllowPromotionalArticles,
		@OnUtc,
		@By)
	SELECT @ID = scope_identity()
   
  END
GO


GO
COMMIT