SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContracts')
    DROP PROCEDURE dbo.[GetContracts]
GO

CREATE PROCEDURE [dbo].[GetContracts]
	
	
	@CustomerCode varchar(64) = NULL,
	@CategoryCode NVARCHAR(50) = NULL,
	@ContractID INT = NULL,	
	@CompanyCode varchar(64) = NULL,
	@BrandCode varchar(64) = NULL,
	@StatusID INT = NULL,
	@Description NVARCHAR(50) = NULL,
	@FirstName NVARCHAR(50) = NULL,
	@LastName NVARCHAR(50) = NULL,
	@BusinessName NVARCHAR(50) = NULL,
	@UserName NVARCHAR(50) = NULL,
	@FiscalCode NVARCHAR(50) = NULL,
	@VatNumber NVARCHAR(50) = NULL,
	@CountryCode NVARCHAR(5) = NULL,
	@OrderCode varchar(64) = NULL,
	@SortBy varchar(50),
	@SortMode varchar(50),
	@CurrentPage int,
	@PageSize int,
	@CountOnly bit,
	@ContractCode varchar(64) = null,
	@TotRec INT = NULL OUTPUT
AS
BEGIN

declare @SearchProdctCatID as int
declare @recCount as int



if @Categorycode is not null begin

--CREATE a temp table to store the subcategories if any for the categorycode
Select @SearchProdctCatID=ProductCategoryID
from COMM_ProductCategories
where [ProductCategoryCode] =@CategoryCode --'pec'


IF OBJECT_ID('dbo.#TempProdCatID') IS NOT NULL  	
	drop table dbo.#TempProdCatID


--get all subcategories

SELECT * INTO dbo.#TempProdCatID 
FROM GetAllSubcategoriesForProduct(@SearchProdctCatID)

--inserting even the actual value

Insert Into dbo.#TempProdCatID values(@SearchProdctCatID)

SELECT A.*
	  FROM (
			SELECT
				CO.ContractID,
				CU.SubjectCode CustomerCode,
				CI.FirstName,
				CI.LastName,
				CI.BusinessName,
				CU.UserName,
				company.SubjectCode CompanyCode,
				BR.BrandCode BrandCode,
				BR.Name AS BrandName,
				CO.Description,
				CO.MainCategoryID,
				PC.ProductCategoryCode,						  	
				CO.StatusID,
				CO.ActivatedOnUtc,
				CO.ExpiresOnUtc,
				CO.DeactivatedOnUtc,
				ROW_NUMBER() OVER ( ORDER BY
										CASE  WHEN @SortBy='ContractID' and @SortMode='asc' then CO.ContractID END ASC,
										CASE  WHEN @SortBy='ContractID' and @SortMode='desc' then CO.ContractID END DESC																			  														  
				) AS RowNum,
				ContractCode
			FROM
				[dbo].[COMM_Contracts] AS CO
				INNER JOIN [dbo].[CUST_Subjects] AS CU ON CO.CustomerSubjectID = CU.SubjectId				
				INNER JOIN [dbo].[CUST_SubjectIdentities] AS CI ON CO.CustomerSubjectID = CI.SubjectId  AND CI.SubjectIdentityTypeId = 1
				INNER JOIN [dbo].[COMM_Brands] AS BR ON CO.SupplierBrandID = BR.BrandID
				inner  join #TempProdCatID temp on ProductCategoryID = CO.MainCategoryID
				inner JOIN [dbo].[COMM_ProductCategories] AS PC ON temp.ProductCategoryID = PC.ProductCategoryID				
				INNER JOIN [dbo].[CUST_Countries] AS CT ON CI.CountryID = CT.CountryID
				INNER JOIN [dbo].[CUST_Subjects] AS company on company.SubjectId=CO.SupplierSubjectID
								

			WHERE
				(@CustomerCode IS NULL OR CU.SubjectCode = @CustomerCode)
				
				AND (@ContractID IS NULL OR CO.ContractID = @ContractID)				
				AND (@CompanyCode IS NULL OR company.SubjectCode = @CompanyCode)
				AND (@BrandCode IS NULL OR BR.BrandCode = @BrandCode)
				AND (@StatusID IS NULL OR CO.StatusID = @StatusID)
				AND (@Description IS NULL OR CO.Description = @Description)
				AND (@FirstName IS NULL OR CI.FirstName = @FirstName)
				AND (@LastName IS NULL OR CI.LastName = @LastName)
				AND (@BusinessName IS NULL OR CI.BusinessName = @BusinessName)
				AND (@UserName IS NULL OR CU.UserName = @UserName)
				AND (@FiscalCode IS NULL OR CI.FiscalCode = @FiscalCode)
				AND (@VatNumber IS NULL OR CI.VatNumber1 = @VatNumber OR CI.VatNumber2 = @VatNumber)
				AND (@CountryCode IS NULL OR CT.IsoCode = @CountryCode)
				and (@ContractCode is null or @ContractCode = CO.ContractCode)
				AND (@OrderCode IS NULL OR Exists(
				Select * 
					  from COMM_ContractsOrders 
					       inner join COMM_Orders on COMM_ContractsOrders.OrderID=COMM_Orders.OrderID	
					 where OrderCode = @OrderCode 
					   AND ContractID = co.ContractID
				))
				)A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	   AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
	   AND (@CountOnly is null or @CountOnly=0)	
	   
		Select @TotRec = COUNT(*)
		FROM
				[dbo].[COMM_Contracts] AS CO
				INNER JOIN [dbo].[CUST_Subjects] AS CU ON CO.CustomerSubjectID = CU.SubjectId				
				INNER JOIN [dbo].[CUST_SubjectIdentities] AS CI ON CO.CustomerSubjectID = CI.SubjectId  AND CI.SubjectIdentityTypeId = 1
				INNER JOIN [dbo].[COMM_Brands] AS BR ON CO.SupplierBrandID = BR.BrandID		
				INNER join #TempProdCatID temp on ProductCategoryID = CO.MainCategoryID
				INNER JOIN [dbo].[COMM_ProductCategories] AS PC ON temp.ProductCategoryID = PC.ProductCategoryID and PC.ProductCategoryID is not null
				INNER JOIN [dbo].[CUST_Countries] AS CT ON CI.CountryID = CT.CountryID
				INNER JOIN [dbo].[CUST_Subjects] AS company on company.SubjectId=CO.SupplierSubjectID
			WHERE
				(@CustomerCode IS NULL OR CU.SubjectCode = @CustomerCode)			
				AND (@ContractID IS NULL OR CO.ContractID = @ContractID)
				AND (@CompanyCode IS NULL OR company.SubjectCode = @CompanyCode)
				AND (@BrandCode IS NULL OR BR.BrandCode = @BrandCode)
				AND (@StatusID IS NULL OR CO.StatusID = @StatusID)
				AND (@Description IS NULL OR CO.Description = @Description)
				AND (@FirstName IS NULL OR CI.FirstName = @FirstName)
				AND (@LastName IS NULL OR CI.LastName = @LastName)
				AND (@BusinessName IS NULL OR CI.BusinessName = @BusinessName)
				AND (@UserName IS NULL OR CU.UserName = @UserName)
				AND (@FiscalCode IS NULL OR CI.FiscalCode = @FiscalCode)
				AND (@VatNumber IS NULL OR CI.VatNumber1 = @VatNumber OR CI.VatNumber2 = @VatNumber)
				AND (@CountryCode IS NULL OR CT.IsoCode = @CountryCode)
				and (@ContractCode is null or @ContractCode = CO.ContractCode)
				AND (@OrderCode IS NULL OR Exists(
				Select * 
					  from COMM_ContractsOrders 
					       inner join COMM_Orders on COMM_ContractsOrders.OrderID=COMM_Orders.OrderID	
					 where OrderCode = @OrderCode 
					   AND ContractID = co.ContractID
				))

drop table dbo.#TempProdCatID 	
end
else
begin
SELECT A.*
	  FROM (
			SELECT
				CO.ContractID,
				CU.SubjectCode CustomerCode,
				CI.FirstName,
				CI.LastName,
				CI.BusinessName,
				CU.UserName,
				company.SubjectCode CompanyCode,
				BR.BrandCode BrandCode,
				BR.Name AS BrandName,
				CO.Description,
				CO.MainCategoryID,
				PC.ProductCategoryCode,						  	
				CO.StatusID,
				CO.ActivatedOnUtc,
				CO.ExpiresOnUtc,
				CO.DeactivatedOnUtc,
				ROW_NUMBER() OVER ( ORDER BY
										CASE  WHEN @SortBy='ContractID' and @SortMode='asc' then CO.ContractID END ASC,
										CASE  WHEN @SortBy='ContractID' and @SortMode='desc' then CO.ContractID END DESC																			  														  
				) AS RowNum,
				ContractCode
			FROM
				[dbo].[COMM_Contracts] AS CO
				INNER JOIN [dbo].[CUST_Subjects] AS CU ON CO.CustomerSubjectID = CU.SubjectId 
				INNER JOIN [dbo].[CUST_SubjectIdentities] AS CI ON CO.CustomerSubjectID = CI.SubjectId  AND CI.SubjectIdentityTypeId = 1
				INNER JOIN [dbo].[COMM_Brands] AS BR ON CO.SupplierBrandID = BR.BrandID
				INNER JOIN [dbo].[COMM_ProductCategories] AS PC ON CO.MainCategoryID = PC.ProductCategoryID
				INNER JOIN [dbo].[CUST_Countries] AS CT ON CI.CountryID = CT.CountryID
				INNER JOIN [dbo].[CUST_Subjects] AS company on company.SubjectId=CO.SupplierSubjectID
			WHERE
				(@CustomerCode IS NULL OR CU.SubjectCode = @CustomerCode)	
				and (@CategoryCode IS NULL OR PC.ProductCategoryCode = @CategoryCode)
				AND (@ContractID IS NULL OR CO.ContractID = @ContractID)
				AND (@CompanyCode IS NULL OR company.SubjectCode = @CompanyCode)
				AND (@BrandCode IS NULL OR BR.BrandCode = @BrandCode)
				AND (@StatusID IS NULL OR CO.StatusID = @StatusID)
				AND (@Description IS NULL OR CO.Description = @Description)
				AND (@FirstName IS NULL OR CI.FirstName = @FirstName)
				AND (@LastName IS NULL OR CI.LastName = @LastName)
				AND (@BusinessName IS NULL OR CI.BusinessName = @BusinessName)
				AND (@UserName IS NULL OR CU.UserName = @UserName)
				AND (@FiscalCode IS NULL OR CI.FiscalCode = @FiscalCode)
				AND (@VatNumber IS NULL OR CI.VatNumber1 = @VatNumber OR CI.VatNumber2 = @VatNumber)
				AND (@CountryCode IS NULL OR CT.IsoCode = @CountryCode)
				and (@ContractCode is null or @ContractCode = CO.ContractCode)
				AND (@OrderCode IS NULL OR Exists(
				Select * 
					  from COMM_ContractsOrders 
					       inner join COMM_Orders on COMM_ContractsOrders.OrderID=COMM_Orders.OrderID	
					 where OrderCode = @OrderCode 
					   AND ContractID = co.ContractID
				))
				)A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	   AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
	   AND (@CountOnly is null or @CountOnly=0)	
	   
		Select @TotRec = COUNT(*)
		FROM
				[dbo].[COMM_Contracts] AS CO
				INNER JOIN [dbo].[CUST_Subjects] AS CU ON CO.CustomerSubjectID = CU.SubjectId 
				INNER JOIN [dbo].[CUST_SubjectIdentities] AS CI ON CO.CustomerSubjectID = CI.SubjectId  AND CI.SubjectIdentityTypeId = 1
				INNER JOIN [dbo].[COMM_Brands] AS BR ON CO.SupplierBrandID = BR.BrandID
				INNER JOIN [dbo].[COMM_ProductCategories] AS PC ON CO.MainCategoryID = PC.ProductCategoryID
				INNER JOIN [dbo].[CUST_Countries] AS CT ON CI.CountryID = CT.CountryID
				INNER JOIN [dbo].[CUST_Subjects] AS company on company.SubjectId=CO.SupplierSubjectID
			WHERE
				(@CustomerCode IS NULL OR CU.SubjectCode = @CustomerCode)	
				and (@CategoryCode IS NULL OR PC.ProductCategoryCode = @CategoryCode)			
				AND (@ContractID IS NULL OR CO.ContractID = @ContractID)
				AND (@CompanyCode IS NULL OR company.SubjectCode = @CompanyCode)
				AND (@BrandCode IS NULL OR BR.BrandCode = @BrandCode)
				AND (@StatusID IS NULL OR CO.StatusID = @StatusID)
				AND (@Description IS NULL OR CO.Description = @Description)
				AND (@FirstName IS NULL OR CI.FirstName = @FirstName)
				AND (@LastName IS NULL OR CI.LastName = @LastName)
				AND (@BusinessName IS NULL OR CI.BusinessName = @BusinessName)
				AND (@UserName IS NULL OR CU.UserName = @UserName)
				AND (@FiscalCode IS NULL OR CI.FiscalCode = @FiscalCode)
				AND (@VatNumber IS NULL OR CI.VatNumber1 = @VatNumber OR CI.VatNumber2 = @VatNumber)
				AND (@CountryCode IS NULL OR CT.IsoCode = @CountryCode)
				and (@ContractCode is null or @ContractCode = CO.ContractCode)
				AND (@OrderCode IS NULL OR Exists(
				Select * 
					  from COMM_ContractsOrders 
					       inner join COMM_Orders on COMM_ContractsOrders.OrderID=COMM_Orders.OrderID	
					 where OrderCode = @OrderCode 
					   AND ContractID = co.ContractID
				))
end
end



			




GO
COMMIT
GO
