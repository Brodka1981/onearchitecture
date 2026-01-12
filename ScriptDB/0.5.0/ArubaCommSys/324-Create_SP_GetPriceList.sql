SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceList')
    DROP PROCEDURE dbo.[GetPriceList]
GO

CREATE procedure [dbo].[GetPriceList]
	
    @PriceListCode nvarchar(50),
    @BrandCode varchar(64)
	
AS
	
Begin	
	
	Select 
	COMM_PriceLists.PriceListID,	
	COMM_PriceLists.PriceListCode,
	COMM_PriceLists.Name,
	COMM_PriceLists.CurrencyID,
	COMM_PriceLists.CreatedBy,
	COMM_PriceLists.CreatedOnUtc,
	COMM_PriceLists.ModifiedBy,
	COMM_PriceLists.ModifyOnUtc,
	COMM_Brands.BrandCode,
	company.SubjectCode CompanyCode,
	COMM_Currencies.CurrencyCode,
	COMM_Currencies.EnglishName CurrencyEnglishName, COMM_Brands.Name BrandName
	FROM COMM_PriceLists 
	inner join  COMM_Currencies on COMM_PriceLists.CurrencyID = COMM_Currencies.CurrencyID
	inner join  COMM_Brands on COMM_PriceLists.BrandID = COMM_Brands.BrandID
	inner join  CUST_Subjects company on company.SubjectID = COMM_Brands.OwnerSubjectID
	Where COMM_PriceLists.PriceListCode = @PriceListCode
	and COMM_Brands.BrandCode = @BrandCode
	
end




GO
COMMIT
GO
