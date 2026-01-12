SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceListBy_BrandCode_Name')
    DROP PROCEDURE dbo.[GetPriceListBy_BrandCode_Name]
GO

CREATE procedure [dbo].[GetPriceListBy_BrandCode_Name]
	
    -- @PriceListCode nvarchar(50),
	@BrandCode varchar(64),
	@Name nvarchar(50)	
	
AS
	
Begin	
	
	Select  p.PriceListID,
		p.PriceListCode,
		p.Name,
		p.CurrencyID,
		COMM_Brands.BrandCode BrandCode,
		company.SubjectCode CompanyCode,	
		COMM_Currencies.CurrencyCode,
		COMM_Currencies.EnglishName CurrencyEnglishName, 
		COMM_Brands.Name BrandName
	FROM COMM_PriceLists p (nolock)
	inner join  COMM_Currencies (nolock) on p.CurrencyID = COMM_Currencies.CurrencyID
	inner join  COMM_Brands (nolock) on p.BrandID = COMM_Brands.BrandID
	inner join CUST_Subjects company on company.SubjectId=p.CompanyID
	Where COMM_Brands.BrandCode = @BrandCode
	and p.Name = @Name
	
end




GO
COMMIT
GO
