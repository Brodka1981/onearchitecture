SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBrands')
    DROP PROCEDURE dbo.[GetBrands]
GO

CREATE procedure [dbo].[GetBrands]
	@CompanyCode varchar(64)
as
Begin

    IF @CompanyCode is not null 
	BEGIN
	
		declare @CompanyID as int
		select	@CompanyID=SubjectID
		from	CUST_Subjects 
		where	SubjectCode=@CompanyCode
    

		select	Brands.BrandCode,
				Brands.Name BrandName, 
				Companies.SubjectCode CompanyCode,
				PriceLists.PriceListCode
		from	COMM_Brands Brands 	 
		inner join		CUST_Subjects Companies on Brands.OwnerSubjectID = Companies.SubjectId and Companies.SubjectTypeId=2
		left outer join COMM_pricelists PriceLists on Brands.PriceListId = PriceLists.PriceListID
		where	Brands.OwnerSubjectID=@CompanyID 

     END
end




GO
COMMIT
GO
