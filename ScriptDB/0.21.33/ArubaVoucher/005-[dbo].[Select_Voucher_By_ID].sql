USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Select_Voucher_By_ID]    Script Date: 23/03/2016 17:50:40 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Select_Voucher_By_ID]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Select_Voucher_By_ID] AS' 
END
GO




ALTER PROCEDURE [dbo].[Select_Voucher_By_ID]   
	@ID int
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
   WHERE Voucher.ID = @ID
     
  END



GO


