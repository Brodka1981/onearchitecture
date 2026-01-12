USE [ArubaVoucher]
GO

/****** Object:  StoredProcedure [dbo].[Search_VoucherUses_Paged]    Script Date: 16/06/2016 13:04:17 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Search_VoucherUses_Paged]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[Search_VoucherUses_Paged] AS' 
END
GO



ALTER PROCEDURE [dbo].[Search_VoucherUses_Paged]  
	@VoucherID int, 
	@VoucherCode varchar(100),
	@Description varchar(2000),
	@ExternalCode nvarchar(100),
	@VoucherCampaignID int,
	@DiscountTypeID int,
	@CompanyCode varchar(100),
	@ProductFamilyCode varchar(100),
	@ArticleCode varchar(100),
	@PurchaseTypeCode varchar(100),
	@UsedFromUtc datetime,
	@UsedToUtc datetime,
	@Username varchar(100),
	@SalesAreaCode varchar(100),
	@OrderCode varchar(100),
	@CurrentPage int,
	@PageSize int,	
	@TotRec INT = NULL OUTPUT,
	@MetadataCode varchar(100) = null
AS 
  BEGIN	
   
	SELECT @TotRec=COUNT(*)
	  FROM [dbo].Voucher as V
	  inner join [dbo].VoucherUse as VU On V.ID = VU.VoucherID
	    
	  WHERE (@VoucherCode is null or V.Code=@VoucherCode)
	  and (@Description is null or V.Description=@Description)
	  AND (@ExternalCode is null or V.ExternalCode like @ExternalCode)
	  AND (@VoucherCampaignID is null or V.VoucherCampaignID like @VoucherCampaignID)
	  AND (@DiscountTypeID is null or V.DiscountTypeID = @DiscountTypeID)
	  AND (@ProductFamilyCode is null or 
		(V.AllowOnlyProductFamilyRules = 0 
			AND NOT EXISTS( Select 1 from VoucherProductFamilyRule VR 
						Where VR.CompanyCode = @CompanyCode AND VR.ProductFamilyCode = @ProductFamilyCode AND VR.Allow = 0) 
		) OR
		(V.AllowOnlyProductFamilyRules = 1 
			AND EXISTS( Select 1 from VoucherProductFamilyRule VR 
				Where VR.CompanyCode = @CompanyCode AND VR.ProductFamilyCode = @ProductFamilyCode AND VR.Allow = 1)
		)
	       )
	  AND (@ArticleCode is null or 
		(V.AllowOnlyArticleRules = 0 
			AND NOT EXISTS( Select 1 from VoucherArticleRule VA 
						Where VA.CompanyCode = @CompanyCode AND VA.ArticleCode = @ArticleCode AND VA.Allow = 0) 
		) OR
		(V.AllowOnlyArticleRules = 1 
			AND EXISTS( Select 1 from VoucherArticleRule VA 
				Where VA.CompanyCode = @CompanyCode AND VA.ArticleCode = @ArticleCode AND VA.Allow = 1)
		)
	       )
	  AND (@PurchaseTypeCode is null or 
		(V.AllowOnlyPurchaseTypeRules = 0 
			AND NOT EXISTS( Select 1 from VoucherPurchaseTypeRule VP 
						Where VP.PurchaseTypeCode = @PurchaseTypeCode AND VP.Allow = 0) 
		) OR
		(V.AllowOnlyPurchaseTypeRules = 1 
			AND EXISTS( Select 1 from VoucherPurchaseTypeRule VP
				Where VP.PurchaseTypeCode = @PurchaseTypeCode AND VP.Allow = 1)
		)
	       )
	  AND (@MetadataCode is null or 
		(V.AllowOnlyMetadataRules = 0 
			AND NOT EXISTS( Select 1 from VoucherMetadataRule VM 
						Where VM.MetadataCode = @MetadataCode AND VM.Allow = 0) 
		) OR
		(V.AllowOnlyMetadataRules = 1 
			AND EXISTS( Select 1 from VoucherMetadataRule VM
				Where VM.MetadataCode = @MetadataCode AND VM.Allow = 1)
		)
	       )	
	  AND (@UsedFromUtc is null or @UsedFromUtc <= VU.UsedOnUtc)
	  AND (@UsedToUtc is null or @UsedToUtc >= VU.UsedOnUtc) 
	  AND (@Username is null or VU.Username=@Username)  
	  AND (@SalesAreaCode is null or VU.SalesAreaCode=@SalesAreaCode)
	  AND (@OrderCode is null or VU.OrderCode=@OrderCode)  
	  AND (@VoucherID is null or V.ID=@VoucherID)
	       
	SELECT * FROM (     
		SELECT V.ID as VoucherID, V.Code as VoucherCode, VU.CompanyCode,VU.ID, VU.Username, VU.OrderCode, VU. UsedOnUtc, VU.SalesAreaCode, VU.DiscountAmount
		,ROW_NUMBER() OVER ( ORDER BY VU.ID) AS RowNum
		  FROM [dbo].Voucher as V
		  inner join [dbo].VoucherUse as VU On V.ID = VU.VoucherID
		    
		  WHERE (@VoucherCode is null or V.Code=@VoucherCode)
		  and (@Description is null or V.Description=@Description)
		  AND (@ExternalCode is null or V.ExternalCode like @ExternalCode)
		  AND (@VoucherCampaignID is null or V.VoucherCampaignID like @VoucherCampaignID)
		  AND (@DiscountTypeID is null or V.DiscountTypeID = @DiscountTypeID)
		  AND (@ProductFamilyCode is null or 
			(V.AllowOnlyProductFamilyRules = 0 
				AND NOT EXISTS( Select 1 from VoucherProductFamilyRule VR 
							Where VR.CompanyCode = @CompanyCode AND VR.ProductFamilyCode = @ProductFamilyCode AND VR.Allow = 0) 
			) OR
			(V.AllowOnlyProductFamilyRules = 1 
				AND EXISTS( Select 1 from VoucherProductFamilyRule VR 
					Where VR.CompanyCode = @CompanyCode AND VR.ProductFamilyCode = @ProductFamilyCode AND VR.Allow = 1)
			)
		       )
		  AND (@ArticleCode is null or 
			(V.AllowOnlyArticleRules = 0 
				AND NOT EXISTS( Select 1 from VoucherArticleRule VA 
							Where VA.CompanyCode = @CompanyCode AND VA.ArticleCode = @ArticleCode AND VA.Allow = 0) 
			) OR
			(V.AllowOnlyArticleRules = 1 
				AND EXISTS( Select 1 from VoucherArticleRule VA 
					Where VA.CompanyCode = @CompanyCode AND VA.ArticleCode = @ArticleCode AND VA.Allow = 1)
			)
		       )
		  AND (@PurchaseTypeCode is null or 
			(V.AllowOnlyPurchaseTypeRules = 0 
				AND NOT EXISTS( Select 1 from VoucherPurchaseTypeRule VP 
							Where VP.PurchaseTypeCode = @PurchaseTypeCode AND VP.Allow = 0) 
			) OR
			(V.AllowOnlyPurchaseTypeRules = 1 
				AND EXISTS( Select 1 from VoucherPurchaseTypeRule VP
					Where VP.PurchaseTypeCode = @PurchaseTypeCode AND VP.Allow = 1)
			)
		       )
		  AND (@MetadataCode is null or 
			(V.AllowOnlyMetadataRules = 0 
				AND NOT EXISTS( Select 1 from VoucherMetadataRule VM 
							Where VM.MetadataCode = @MetadataCode AND VM.Allow = 0) 
			) OR
			(V.AllowOnlyMetadataRules = 1 
				AND EXISTS( Select 1 from VoucherMetadataRule VM
					Where VM.MetadataCode = @MetadataCode AND VM.Allow = 1)
			)
	       )
		  AND (@UsedFromUtc is null or @UsedFromUtc <= VU.UsedOnUtc)
		  AND (@UsedToUtc is null or @UsedToUtc >= VU.UsedOnUtc) 
		  AND (@Username is null or VU.Username=@Username)  
		  AND (@SalesAreaCode is null or VU.SalesAreaCode=@SalesAreaCode)
		  AND (@OrderCode is null or VU.OrderCode=@OrderCode)
		  AND (@VoucherID is null or V.ID=@VoucherID)
		)as A
		WHERE
		(@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
	       
  END


GO


