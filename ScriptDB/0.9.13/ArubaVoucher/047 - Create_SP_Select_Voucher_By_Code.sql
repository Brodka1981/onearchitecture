SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Select_Voucher_By_Code')
	DROP PROCEDURE dbo.Select_Voucher_By_Code
GO

CREATE PROCEDURE [dbo].[Select_Voucher_By_Code]   
	@Code nvarchar(100)
AS 
  BEGIN
	
   SELECT  ID,
           Version,
           Code,
           Description,
           ExternalCode,
           VoucherCampaignID,
           AllowOnlyValidRangeRules,
           AllowOnlyCompanyRules,
           AllowOnlyLoginRules,
           AllowOnlySalesAreaRules,
           AllowOnlyProductFamilyRules,
           AllowOnlyArticleRules,
           AllowOnlyPurchaseTypeRules,
           AllowPromotionalArticles,
           DiscountArticleCode,
           DiscountTypeID,
           DiscountValue,
           MaxDiscountTypeID,
           MaxDiscountValue,
           MaxDiscountThresholdActionID,
           MinDiscountedTypeID,
           MinDiscountedValue,
           MinDiscountedThresholdActionID,
           SameLoginMaxNumberOfUses,
           MaxNumberOfUses,
           Deleted,
           CreatedOnUtc,
           CreatedBy,
           ModifiedOnUtc,
           ModifiedBy,
           DeletedOnUtc,
           DeletedBy
   FROM dbo.Voucher 
   WHERE Voucher.Code = @Code
   
     
  END
GO

COMMIT