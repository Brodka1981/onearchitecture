USE ArubaVoucher
GO
/****** Object:  StoredProcedure USP_Search_PromotionalVouchers  Script Date: 27/11/2015 17:09:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Search_PromotionalVouchers')
   exec('CREATE PROCEDURE USP_Search_PromotionalVouchers AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_Search_PromotionalVouchers

	@ValidityDateBegin DATETIME,
	@ValidityDateEnd DATETIME,
	@ProductFamilyCode VARCHAR(100) = NULL,
	@SalesAreaCode VARCHAR(100) = NULL,
	@CompanyCode VARCHAR(100) = NULL,
	@ArticleID VARCHAR(100) = NULL

AS 
  BEGIN	

	SELECT v.ID, v.Code, v.DiscountTypeID, v.DiscountValue, v.MaxNumberOfUses
			, vvrr.ValidityBEGINUtc, vvrr.ValidityENDUtc
			, v.AllowOnlyProductFamilyRules, V.AllowOnlySalesAreaRules, v.AllowOnlyArticleRules, v.AllowOnlyCompanyRules, v.AllowOnlyValidRangeRules
	FROM Voucher v
		LEFT OUTER JOIN VoucherValidityRangeRule vvrr on vvrr.VoucherID = v.ID
	WHERE 
		v.AllowPromotionalArticles = 1
		AND (v.MaxNumberOfUses IS NULL OR v.MaxNumberOfUses > 1 )
		AND LEN(v.Code) < 36 -- ESCLUDO I TEMPLATE

		--FAMILY
	  AND (@ProductFamilyCode is null or 
		(V.AllowOnlyProductFamilyRules = 0) OR
		(V.AllowOnlyProductFamilyRules = 1 
			AND EXISTS( Select 1 from VoucherProductFamilyRule VF 
				Where VF.CompanyCode = @CompanyCode AND VF.ProductFamilyCode = @ProductFamilyCode AND VF.Allow = 1 AND VF.VoucherID = v.ID)
		)
	  )

	  --AREACODE
	  AND (@SalesAreaCode is null OR 
			@SalesAreaCode = '' OR
		(V.AllowOnlySalesAreaRules = 0) OR
		(V.AllowOnlySalesAreaRules = 1 
			AND EXISTS( Select 1 from VoucherSalesAreaRule VR 
				Where VR.CompanyCode = @CompanyCode AND VR.SalesAreaCode = @SalesAreaCode AND VR.Allow = 1 AND VR.VoucherID = v.ID)
		)
	  )

	  --ARTICLE
	  AND (@ArticleID is null OR
			@ArticleID = '' OR
		(v.AllowOnlyArticleRules = 0) OR
		(v.AllowOnlyArticleRules = 1
			AND EXISTS( Select 1 from VoucherArticleRule VA 
				Where VA.CompanyCode = @CompanyCode AND VA.ArticleCode = @ArticleID AND VA.Allow = 1 AND VA.VoucherID = v.ID)
			)
		)


		--COMPANY
	  AND (@CompanyCode is null OR
		(v.AllowOnlyCompanyRules = 0) OR
		(v.AllowOnlyCompanyRules = 1
			AND EXISTS( Select 1 from VoucherCompanyRule VC 
				Where VC.CompanyCode = @CompanyCode AND VC.Allow = 1 AND VC.VoucherID = v.ID)
			)
		)
		
		-- DATES
		AND (v.AllowOnlyValidRangeRules = 0 OR
			(v.AllowOnlyValidRangeRules = 1
				AND EXISTS ( SELECT 1 FROM VoucherValidityRangeRule VV
							WHERE 
							(
								(@ValidityDateBegin <= VV.ValidityBeginUtc
								AND @ValidityDateEnd >= VV.ValidityBeginUtc)
								OR
								(@ValidityDateBegin >= VV.ValidityBeginUtc
								AND @ValidityDateBegin <= VV.ValidityEndUtc)
							)
							AND VV.Allow = 1
							AND VV.VoucherID = v.ID
				)
			)
		)




  END