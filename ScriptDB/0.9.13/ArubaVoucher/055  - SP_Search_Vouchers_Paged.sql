SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Search_Vouchers_Paged')
	DROP PROCEDURE dbo.Search_Vouchers_Paged
GO

CREATE PROCEDURE [dbo].Search_Vouchers_Paged   
	@Code varchar(100),
	@Description varchar(2000),
	@ExternalCode nvarchar(100),
	@VoucherCampaignID int,
	@DiscountTypeID int,
	@CompanyCode varchar(100),
	@Deleted bit,
	@CreatedFromUtc datetime,
	@CreatedToUtc datetime,
	@SalesAreaCode varchar(100),
	@ProductFamilyCode varchar(100),
	@Username varchar(100),
	@CurrentPage int,
	@PageSize int,	
	@TotRec INT = NULL OUTPUT
AS 
  BEGIN	
   
	SELECT @TotRec=COUNT(*)
	  FROM [dbo].Voucher as V
	    
	  WHERE (@Code is null or V.Code=@Code)
	  AND (@Description is null or V.Description like @Description)
	  AND (@ExternalCode is null or V.ExternalCode like @ExternalCode)
	  AND (@VoucherCampaignID is null or V.VoucherCampaignID like @VoucherCampaignID)
	  AND (@DiscountTypeID is null or V.DiscountTypeID = @DiscountTypeID)
	  AND (@Deleted is null or V.Deleted=@Deleted)
	  AND (@CreatedFromUtc is null or @CreatedFromUtc <= V.CreatedOnUtc)
	  AND (@CreatedToUtc is null or @CreatedToUtc >= V.CreatedOnUtc)
	  AND (@SalesAreaCode is null or 
		(V.AllowOnlySalesAreaRules = 0) OR
		(V.AllowOnlySalesAreaRules = 1 
			AND EXISTS( Select 1 from VoucherSalesAreaRule VR 
				Where VR.CompanyCode = @CompanyCode AND VR.SalesAreaCode = @SalesAreaCode AND VR.Allow = 1)
		)
	  )
	  AND (@ProductFamilyCode is null or 
		(V.AllowOnlyProductFamilyRules = 0) OR
		(V.AllowOnlyProductFamilyRules = 1 
			AND EXISTS( Select 1 from VoucherProductFamilyRule VR 
				Where VR.CompanyCode = @CompanyCode AND VR.ProductFamilyCode = @ProductFamilyCode AND VR.Allow = 1)
		)
	  )
	  AND (@Username is null or 
		(V.AllowOnlyLoginRules = 0) OR
		(V.AllowOnlyLoginRules = 1 
			AND EXISTS( Select 1 from VoucherLoginRule VL 
				Where VL.CompanyCode = @CompanyCode AND VL.Username = @Username AND VL.Allow = 1)
		)
	  )
	       
	  SELECT * FROM (     
		SELECT V.ID, V.Code,V.Description, V.CreatedOnUtc, V.CreatedBy, V.ModifiedOnUtc, V.ModifiedBy
		,ROW_NUMBER() OVER ( ORDER BY V.ID desc) AS RowNum
		  FROM [dbo].Voucher as V
		    
		  WHERE (@Code is null or V.Code=@Code)
		  AND (@Description is null or V.Description like @Description)
		  AND (@ExternalCode is null or V.ExternalCode like @ExternalCode)
		  AND (@VoucherCampaignID is null or V.VoucherCampaignID like @VoucherCampaignID)
		  AND (@DiscountTypeID is null or V.DiscountTypeID = @DiscountTypeID)
		  AND (@Deleted is null or V.Deleted=@Deleted)
		  AND (@CreatedFromUtc is null or @CreatedFromUtc <= V.CreatedOnUtc)
		  AND (@CreatedToUtc is null or @CreatedToUtc >= V.CreatedOnUtc)
		  AND (@SalesAreaCode is null or 
		(V.AllowOnlySalesAreaRules = 0) OR
		(V.AllowOnlySalesAreaRules = 1 
			AND EXISTS( Select 1 from VoucherSalesAreaRule VR 
				Where VR.CompanyCode = @CompanyCode AND VR.SalesAreaCode = @SalesAreaCode AND VR.Allow = 1)
		)
	  )
	  AND (@ProductFamilyCode is null or 
		(V.AllowOnlyProductFamilyRules = 0) OR
		(V.AllowOnlyProductFamilyRules = 1 
			AND EXISTS( Select 1 from VoucherProductFamilyRule VR 
				Where VR.CompanyCode = @CompanyCode AND VR.ProductFamilyCode = @ProductFamilyCode AND VR.Allow = 1)
		)
	  )
	  AND (@Username is null or 
		(V.AllowOnlyLoginRules = 0) OR
		(V.AllowOnlyLoginRules = 1 
			AND EXISTS( Select 1 from VoucherLoginRule VL 
				Where VL.CompanyCode = @CompanyCode AND VL.Username = @Username AND VL.Allow = 1)
		)
	  )
	 )as A
	 WHERE
	 (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
	 AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
	       
  END
GO

COMMIT