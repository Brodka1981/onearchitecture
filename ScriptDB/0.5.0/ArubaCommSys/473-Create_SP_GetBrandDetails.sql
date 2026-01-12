SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBrandDetails')
    DROP PROCEDURE dbo.[GetBrandDetails]
GO

CREATE PROCEDURE [dbo].[GetBrandDetails]
	@BrandCode varchar(50)
AS
Begin    
	BEGIN
		SELECT TOP 1	Brands.BrandCode,
				Brands.Name BrandName, 
				Companies.SubjectCode CompanyCode,
				PriceLists.PriceListCode
		FROM	COMM_Brands Brands 	 
		INNER JOIN		CUST_Subjects Companies on Brands.OwnerSubjectID = Companies.SubjectId and Companies.SubjectTypeId=2
		LEFT OUTER JOIN COMM_pricelists PriceLists on Brands.PriceListId = PriceLists.PriceListID
		WHERE	Brands.BrandCode = @BrandCode

     END
END


GO
COMMIT
GO