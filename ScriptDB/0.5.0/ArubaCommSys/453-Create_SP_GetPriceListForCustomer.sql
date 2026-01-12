SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceListForCustomer')
    DROP PROCEDURE dbo.[GetPriceListForCustomer]
GO

CREATE PROCEDURE [dbo].[GetPriceListForCustomer]
	@CustomerCode varchar(60) = NULL,
	@BrandCode varchar(64) = NULL
AS
BEGIN
	declare @BrandID as int
	select @BrandID=max(BrandID)
	  from COMM_Brands  
	 where UPPER(BrandCode)=UPPER(@BrandCode)
	 
	SELECT  p.PriceListID,
		UPPER(p.PriceListCode) AS PriceListCode,
		p.Name,
		UPPER(currencies.CurrencyCode) AS CurrencyCode,
		UPPER(b.BrandCode) AS BrandCode,
		UPPER(company.SubjectCode) AS CompanyCode		
	FROM dbo.COMM_PriceLists p
	     inner join COMM_Brands b on b.BrandId=p.BrandID
	     inner join CUST_Subjects company on company.SubjectId=p.CompanyID
	     inner join COMM_Currencies currencies on p.CurrencyID = currencies.CurrencyID
	WHERE p.PriceListID = COALESCE((SELECT PriceListID FROM dbo.CUST_Subjects WHERE UPPER(SubjectCode) = UPPER(@CustomerCode)), (SELECT PriceListID FROM dbo.COMM_Brands WHERE BrandId = @BrandID), '0')
END




GO
COMMIT
GO
