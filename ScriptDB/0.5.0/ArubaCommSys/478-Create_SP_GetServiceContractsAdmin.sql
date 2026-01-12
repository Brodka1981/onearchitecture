SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServiceContractsAdmin')
    DROP PROCEDURE dbo.[GetServiceContractsAdmin]
GO

CREATE procedure [dbo].[GetServiceContractsAdmin]	
	@CompanyCode varchar(64),
	@BrandCode varchar(64),
	@ContractCode varchar(64),
	@Username nvarchar(50),
	@ContractStatusID int,	
	@IsProcessing bit,
	@FirstName nvarchar(50),
	@LastName nvarchar(50),
	@BusinessName nvarchar(100),
	@FiscalCode nvarchar(50),
	@VatNumber nvarchar(50),
	@CountryCode varchar(4),
	@OnlyWithElementsWithStatusID varchar(100),
	@ActivationDateUtcBegin datetime,
	@ActivationDateUtcEnd datetime,
	@RenewalDateUtcBegin datetime,
	@RenewalDateUtcEnd datetime,
	@ExpiresOnUtcBegin datetime,
	@ExpiresOnUtcEnd datetime,
	@DeactivatedOnUtcBegin datetime,
	@DeactivatedOnUtcEnd datetime,
	@SortBy varchar(50),
	@SortMode varchar(50),
	@CurrentPage int,
	@PageSize int,
	@CountOnly bit,		
	@TotRec INT = NULL OUTPUT	
as
Begin
	
	select @TotRec=COUNT(*)
	  from COMM_Contracts contract
	       inner join CUST_Subjects customer on  contract.CustomerSubjectID=customer.SubjectId
	       inner join CUST_SubjectIdentities customerIdentity on  customer.SubjectId=customerIdentity.SubjectId and customerIdentity.SubjectIdentityTypeId=1
	       inner join CUST_Subjects company on  contract.SupplierSubjectID=company.SubjectId 
	       inner join CUST_SubjectIdentities companyIdentity on  companyIdentity.SubjectId=company.SubjectId 	
	       inner join COMM_Brands brand on  contract.SupplierBrandID=brand.BrandId  
	       left join COMM_ProductCategories productCategory on  contract.MainCategoryID=productCategory.ProductCategoryID
	       left join CUST_Countries country	on  customerIdentity.CountryID=country.CountryID
	 where (@CompanyCode is null or company.SubjectCode=@CompanyCode)
	   and (@BrandCode is null or brand.BrandCode=@BrandCode)
	   and (@ContractCode is null or contract.ContractCode=@ContractCode)	
	   and (@Username is null or customer.UserName=@Username)
	   and (@ContractStatusID is null or (contract.StatusID in (Select ID From fnSplitter(@ContractStatusID,','))))		   
	   and (@IsProcessing is null or contract.IsProcessing=@IsProcessing)	
	   and (@FirstName is null or customerIdentity.FirstName LIKE (@FirstName + '%'))	
	   and (@LastName is null or customerIdentity.LastName LIKE (@LastName + '%'))	
	   and (@BusinessName is null or customerIdentity.BusinessName LIKE (@BusinessName + '%'))
	   and (@FiscalCode is null or customerIdentity.FiscalCode LIKE (@FiscalCode + '%'))
	   and (@VatNumber is null or customerIdentity.VatNumber1  LIKE (@VatNumber + '%') or customerIdentity.VatNumber2 LIKE (@VatNumber + '%'))
	   and (@CountryCode is null or country.ITFCCode=@CountryCode)	
	   and (@OnlyWithElementsWithStatusID is null 
		or contract.ContractID in (select ContractID 
					     from COMM_ContractElements   
					    where StatusID in (Select ID From fnSplitter(@OnlyWithElementsWithStatusID,','))))	
	   and (@ActivationDateUtcBegin is null or contract.ActivatedOnUtc>=@ActivationDateUtcBegin)									  
	   and (@ActivationDateUtcEnd is null or contract.ActivatedOnUtc<=@ActivationDateUtcEnd)									  
	   --and (@RenewalDateUtcBegin is null or contract.RenewedOnUtc>=@RenewalDateUtcBegin)									  
	   --and (@RenewalDateUtcEnd is null or contract.RenewedOnUtc<=@RenewalDateUtcEnd)
	   and (@ExpiresOnUtcBegin is null or contract.ExpiresOnUtc>=@ExpiresOnUtcBegin)									  
	   and (@ExpiresOnUtcEnd is null or contract.ExpiresOnUtc<=@ExpiresOnUtcEnd)
	   and (@DeactivatedOnUtcBegin is null or contract.DeactivatedOnUtc>=@DeactivatedOnUtcBegin)									  
	   and (@DeactivatedOnUtcEnd is null or contract.DeactivatedOnUtc<=@DeactivatedOnUtcEnd)
	
	
	SELECT A.*
	  FROM (select company.SubjectCode CompanyCode,companyIdentity.BusinessName CompanyName,brand.BrandCode,brand.Name BrandName,
		       contract.ContractCode,contract.StatusID ContractStatusID,contract.IsProcessing IsProcessing,
		       productCategory.ProductCategoryCode MainCategoryCode,contract.Description,contract.ActivatedOnUtc,
		       contract.ExpiresOnUtc,customer.SubjectCode CustomerCode,customer.UserName Username,
		       customerIdentity.FirstName FirstName,customerIdentity.LastName LastName,customerIdentity.BusinessName,
		       ROW_NUMBER() OVER ( ORDER BY
				CASE  WHEN @SortBy='CompanyName' and @SortMode='asc' then companyIdentity.BusinessName END ASC,
				CASE  WHEN @SortBy='CompanyName' and @SortMode='desc' then companyIdentity.BusinessName END DESC,
				CASE  WHEN @SortBy='BrandName' and @SortMode='asc' then brand.Name END ASC,
				CASE  WHEN @SortBy='BrandName' and @SortMode='desc' then brand.Name END DESC,
				CASE  WHEN @SortBy='ContractCode' and @SortMode='asc' then contract.ContractCode END ASC,
				CASE  WHEN @SortBy='ContractCode' and @SortMode='desc' then contract.ContractCode END DESC,
				CASE  WHEN @SortBy='ContractStatusID' and @SortMode='asc' then contract.StatusID END ASC,
				CASE  WHEN @SortBy='ContractStatusID' and @SortMode='desc' then contract.StatusID END DESC,
				CASE  WHEN @SortBy='MainCategoryCode' and @SortMode='asc' then productCategory.ProductCategoryCode END ASC,
				CASE  WHEN @SortBy='MainCategoryCode' and @SortMode='desc' then productCategory.ProductCategoryCode END DESC,
				CASE  WHEN @SortBy='Description' and @SortMode='asc' then contract.Description END ASC,
				CASE  WHEN @SortBy='Description' and @SortMode='desc' then contract.Description END DESC,				
				CASE  WHEN @SortBy='ActivatedOnUtc' and @SortMode='asc' then contract.ActivatedOnUtc END ASC,
				CASE  WHEN @SortBy='ActivatedOnUtc' and @SortMode='desc' then contract.ActivatedOnUtc END DESC,				
				CASE  WHEN @SortBy='ExpiresOnUtc' and @SortMode='asc' then contract.ExpiresOnUtc END ASC,
				CASE  WHEN @SortBy='ExpiresOnUtc' and @SortMode='desc' then contract.ExpiresOnUtc END DESC,				
				CASE  WHEN @SortBy='Username' and @SortMode='asc' then customer.UserName END ASC,
				CASE  WHEN @SortBy='Username' and @SortMode='desc' then customer.UserName END DESC,				
				CASE  WHEN @SortBy='LastName' and @SortMode='asc' then customerIdentity.LastName END ASC,
				CASE  WHEN @SortBy='LastName' and @SortMode='desc' then customerIdentity.LastName END DESC,				
				CASE  WHEN @SortBy='FirstName' and @SortMode='asc' then customerIdentity.FirstName END ASC,
				CASE  WHEN @SortBy='FirstName' and @SortMode='desc' then customerIdentity.FirstName END DESC,
				CASE  WHEN @SortBy='BusinessName' and @SortMode='asc' then customerIdentity.BusinessName END ASC,
				CASE  WHEN @SortBy='BusinessName' and @SortMode='desc' then customerIdentity.BusinessName END DESC) AS RowNum
		  from COMM_Contracts contract
		       inner join CUST_Subjects customer on  contract.CustomerSubjectID=customer.SubjectId
	               inner join CUST_SubjectIdentities customerIdentity on  customer.SubjectId=customerIdentity.SubjectId and customerIdentity.SubjectIdentityTypeId=1
	               inner join CUST_Subjects company on  contract.SupplierSubjectID=company.SubjectId 
	               inner join CUST_SubjectIdentities companyIdentity on  companyIdentity.SubjectId=company.SubjectId 	
	               inner join COMM_Brands brand on  contract.SupplierBrandID=brand.BrandId  
	               left join COMM_ProductCategories productCategory on  contract.MainCategoryID=productCategory.ProductCategoryID
	               left join CUST_Countries country	on  customerIdentity.CountryID=country.CountryID
		 where (@CompanyCode is null or company.SubjectCode=@CompanyCode)
		   and (@BrandCode is null or brand.BrandCode=@BrandCode)
		   and (@ContractCode is null or contract.ContractCode=@ContractCode)	
		   and (@Username is null or customer.UserName=@Username)
		   and (@ContractStatusID is null or (contract.StatusID in (Select ID From fnSplitter(@ContractStatusID,','))))		   
		   and (@IsProcessing is null or contract.IsProcessing=@IsProcessing)	
		   and (@FirstName is null or customerIdentity.FirstName LIKE (@FirstName + '%'))	
		   and (@LastName is null or customerIdentity.LastName LIKE (@LastName + '%'))	
		   and (@BusinessName is null or customerIdentity.BusinessName LIKE (@BusinessName + '%'))
		   and (@FiscalCode is null or customerIdentity.FiscalCode LIKE (@FiscalCode + '%'))
		   and (@VatNumber is null or customerIdentity.VatNumber1  LIKE (@VatNumber + '%') or customerIdentity.VatNumber2 LIKE (@VatNumber + '%'))
		   and (@CountryCode is null or country.ITFCCode=@CountryCode)	
		   and (@OnlyWithElementsWithStatusID is null 
		        or contract.ContractID in (select ContractID 
					             from COMM_ContractElements   
					            where StatusID in (Select ID From fnSplitter(@OnlyWithElementsWithStatusID,','))))	
		   and (@ActivationDateUtcBegin is null or contract.ActivatedOnUtc>=@ActivationDateUtcBegin)									  
		   and (@ActivationDateUtcEnd is null or contract.ActivatedOnUtc<=@ActivationDateUtcEnd)									  
		   --and (@RenewalDateUtcBegin is null or contract.RenewedOnUtc>=@RenewalDateUtcBegin)									  
		   --and (@RenewalDateUtcEnd is null or contract.RenewedOnUtc<=@RenewalDateUtcEnd)
		   and (@ExpiresOnUtcBegin is null or contract.ExpiresOnUtc>=@ExpiresOnUtcBegin)									  
		   and (@ExpiresOnUtcEnd is null or contract.ExpiresOnUtc<=@ExpiresOnUtcEnd)
		   and (@DeactivatedOnUtcBegin is null or contract.DeactivatedOnUtc>=@DeactivatedOnUtcBegin)									  
		   and (@DeactivatedOnUtcEnd is null or contract.DeactivatedOnUtc<=@DeactivatedOnUtcEnd))A
	     WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	       AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
	       AND (@CountOnly is null or @CountOnly=0)					
       			  
end
go

commit
