USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Update_Voucher_and_Template    Script Date: 12/10/2015 09:39:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Update_Voucher_and_Template')
   exec('CREATE PROCEDURE USP_Update_Voucher_and_Template AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Update_Voucher_and_Template
	@TemplateID INT,
	@TemplateDescription NVARCHAR(2000),
	@ValidityBeginUtc DATETIME,
	@ValidityEndUtc DATETIME,
	@Code nvarchar(100),
	@VoucherDescription NVARCHAR(2000),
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
	@By nvarchar(100)
AS 
  BEGIN   
	
	DECLARE @VoucherID INT
	SET @VoucherID = (SELECT VoucherID FROM VoucherTemplate WHERE ID = @TemplateID)
	EXEC Update_Voucher @Code, @VoucherDescription, @ExternalCode, @VoucherCampaignID, @DiscountArticleCode,
		@DiscountTypeID, @DiscountValue, @MaxDiscountTypeID, @MaxDiscountValue,
		@MaxDiscountThresholdActionID, @MinDiscountedTypeID, @MinDiscountedValue,
		@MinDiscountedThresholdActionID, @SameLoginMaxNumberOfUses,
		@MaxNumberOfUses, @AllowOnlyValidRangeRules, @AllowOnlyCompanyRules,
		@AllowOnlyLoginRules, @AllowOnlySalesAreaRules, @AllowOnlyProductFamilyRules,
		@AllowOnlyArticleRules, @AllowOnlyPurchaseTypeRules, @AllowPromotionalArticles, @OnUtc, @By, @VoucherID   
   
	UPDATE VoucherTemplate
	SET Description = @TemplateDescription, ValidityBeginUtc = @ValidityBeginUtc, ValidityEndUtc = @ValidityEndUtc
	WHERE ID = @TemplateID
	
  END
