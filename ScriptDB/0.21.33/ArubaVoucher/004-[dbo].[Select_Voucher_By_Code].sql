USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Select_Voucher_By_Code]    Script Date: 23/03/2016 17:50:23 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Select_Voucher_By_Code]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Select_Voucher_By_Code] AS' 
END
GO




ALTER PROCEDURE [dbo].[Select_Voucher_By_Code]   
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
		   AllowOnlyMetadataRules,
           AllowPromotionalArticles,
		   ApplyOnlyOnFirstDiscountable,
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


