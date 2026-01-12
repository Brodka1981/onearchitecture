USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomers')
	DROP PROCEDURE [dbo].[GetCustomers]	
GO

CREATE PROCEDURE [dbo].[GetCustomers]	
    @CountOnly bit,
	@CustomerTypeID int,
	@CompanyCode varchar(64),
	@BrandCode varchar(50),
	@UserName varchar(50),
	@RegisterDateMin datetime,
	@RegisterDateMax datetime,
	@FirstName varchar(50),
	@LastName varchar(50),
	@BusinessName varchar(50),
	@FiscalCode varchar(50),
	@VatNumber varchar(50),
	@CountryCode varchar(4),
	@ProvinceCode varchar(64),
	@CityCode varchar(64), 
	@CityName varchar(50),
	@StreetAddress varchar(100),
	@ZipCode varchar(10),
	@PhoneNumber varchar(20),
	@MobilePhoneNumber varchar(20),
	@Email varchar(50),
	@SortBy varchar(50),
	@SortMode varchar(50),
	@CurrentPage int,
	@PageSize int,	
	@PriceListCode varchar(50) = null,
	@CustomerCode varchar(64) = null,
	@OnlyActive bit = 0,
	@TotRec INT = NULL OUTPUT	
as
Begin
	
       declare @PriceListID int
        select @PriceListID=MAX(PriceListID)
          from COMM_PriceLists
         where PriceListCode = @PriceListCode 
         
	declare @CompanyID as int
	select	@CompanyID=SubjectID
	from	CUST_Subjects 
	where	SubjectCode=@CompanyCode
    
    declare @BrandID as int
	select	@BrandID=BrandID
	from	COMM_Brands  
	where	BrandCode=@BrandCode	
	and		OwnerSubjectID = @CompanyID
	
	SELECT @TotRec=COUNT(distinct Customers.SubjectID)
	  FROM [CUST_Subjects] Customers
	       inner join [CUST_SubjectIdentities] Identities on Identities.SubjectId=Customers.SubjectId								   
	       inner join [COMM_Brands] Brands on Brands.BrandId=Customers.ParentSubjectBrandId
	       left join [CUST_Cities] ResCities on ResCities.CityID=Identities.CityID 
	       left join [CUST_Countries] ResCountries on ResCountries.CountryID=Identities.CountryID 
	       left join [CUST_Subjects] Companies on Companies.SubjectId = Customers.ParentSubjectId and Companies.SubjectTypeId = 2
	       left join [CUST_SubjectIdentities] CompanyIdentities on CompanyIdentities.SubjectId = Companies.SubjectId and CompanyIdentities.SubjectIdentityTypeId = 1
	       left join [CUST_Provinces] ResProv on ResProv.ProvinceID=ResCities.ProvinceID
	       left join [COMM_PriceLists] PriceList_Brand on Brands.PriceListID=PriceList_Brand.PriceListID	
	       left join [COMM_PriceLists] PriceList_Customers on Customers.PriceListID=PriceList_Customers.PriceListID			   		   			   		   
	 WHERE (@CustomerTypeID is null or Identities.SubjectIdentityLegalTypeId=@CustomerTypeID)
	   AND (@CompanyID is null or Brands.OwnerSubjectID=@CompanyID)
	   AND (@BrandID is null or Customers.ParentSubjectBrandId=@BrandID)
	   AND (@UserName is null or Customers.UserName LIKE (@UserName + '%'))
	   AND (@RegisterDateMin is null or Customers.CreatedOnUtc>=@RegisterDateMin)
	   AND (@RegisterDateMax is null or Customers.CreatedOnUtc<=@RegisterDateMax)
	   AND (@FirstName is null or Identities.FirstName LIKE (@FirstName + '%'))
	   AND (@LastName is null or Identities.LastName LIKE (@LastName + '%'))
	   AND (@BusinessName is null or Identities.BusinessName LIKE (@BusinessName + '%'))
	   AND (@FiscalCode is null or Identities.FiscalCode LIKE (@FiscalCode + '%'))
	   AND (@VatNumber is null or Identities.VatNumber1  LIKE (@VatNumber + '%') or Identities.VatNumber2 LIKE (@VatNumber + '%'))
	   --AND (@CountryID is null or Identities.CountryID=@CountryID)
	   AND (@CountryCode is null or ResCountries.IsoCode = @CountryCode)
	   --AND (@ProvinceID is null or ResProv.ProvinceID=@ProvinceID)
	   AND (@ProvinceCode is null or ResProv.Code = @ProvinceCode)
	   --AND (@CityID is null or Identities.CityID=@CityID)
	   AND (@CityCode is null or ResCities.Code = @CityCode)
	   AND (@CityName is null or ResCities.NameEnglish=@CityName)
	   AND (@StreetAddress is null or Identities.StreetAddress=@StreetAddress)
	   AND (@ZipCode is null or Identities.ZipCode=@ZipCode)
	   AND (@PhoneNumber is null or Identities.PhoneNumber=@PhoneNumber)
	   AND (@MobilePhoneNumber is null or Identities.MobilePhoneNumber=@MobilePhoneNumber)
	   AND (@Email is null or Identities.Email=@Email)	   
	   AND (@PriceListID is null or Customers.PriceListID = @PriceListID)
	   AND (@CustomerCode is null or Customers.SubjectCode = @CustomerCode)
	   AND (@OnlyActive = 0 OR (@OnlyActive = 1 AND Customers.StatusId = 1))
	   AND Customers.SubjectTypeId = 4 --Type Customer
	   AND Identities.SubjectIdentityTypeId=1 --only main
	
	SELECT A.*
	  FROM (SELECT Brands.BrandCode, Brands.Name BrandName, 
			   Companies.SubjectCode CompanyCode, CompanyIdentities.BusinessName CompanyName,
			   Customers.SubjectId CustomerId,Identities.SubjectIdentityLegalTypeId CustomerTypeID,
		       Identities.FirstName,Identities.LastName,Identities.BusinessName,
		       Customers.UserName,Identities.FiscalCode,Identities.VatNumber1,Identities.VatNumber2,
		       Identities.PhoneNumber, Identities.MobilePhoneNumber, Identities.FaxNumber,
		       Identities.Email,Identities.SecondaryEmail,
		       cast((case isnull(PriceList_Customers.PriceListCode, '') when '' then 0 else 1 end) as bit) HasDefaultPriceList,
		       coalesce(PriceList_Customers.PriceListCode, PriceList_Brand.PriceListCode ) PriceListCode,
		       coalesce(PriceList_Customers.Name, PriceList_Brand.Name ) PriceListName,
		       
						 
				 ROW_NUMBER() OVER ( ORDER BY
						CASE  WHEN (IsNull(@SortBy, '') = '') THEN Customers.SubjectId END ASC,
						
						CASE  WHEN @SortBy='Company' and @SortMode='asc' then CompanyIdentities.BusinessName END ASC,
					    CASE  WHEN @SortBy='Company' and @SortMode='desc' then CompanyIdentities.BusinessName END DESC,
						
						CASE  WHEN @SortBy='BrandName' and @SortMode='asc' then Brands.Name END ASC,
					    CASE  WHEN @SortBy='BrandName' and @SortMode='desc' then Brands.Name END DESC,
						
						CASE  WHEN @SortBy='Name' and @SortMode='asc' then Identities.FirstName END ASC,
					    CASE  WHEN @SortBy='Name' and @SortMode='desc' then Identities.FirstName END DESC,
						
						CASE  WHEN @SortBy='SurName' and @SortMode='asc' then Identities.LastName END ASC,
					    CASE  WHEN @SortBy='SurName' and @SortMode='desc' then Identities.LastName END DESC,
						
						CASE  WHEN @SortBy='BusinessName' and @SortMode='asc' then Identities.BusinessName END ASC,
					    CASE  WHEN @SortBy='BusinessName' and @SortMode='desc' then Identities.BusinessName END DESC,
						
						CASE  WHEN @SortBy='FiscalCode' and @SortMode='asc' then Identities.FiscalCode END ASC,
					    CASE  WHEN @SortBy='FiscalCode' and @SortMode='desc' then Identities.FiscalCode END DESC,
						
						CASE  WHEN @SortBy='VatNumber' and @SortMode='asc' then Identities.VatNumber1 END ASC,
					    CASE  WHEN @SortBy='VatNumber' and @SortMode='desc' then Identities.VatNumber1 END DESC,
						
						CASE  WHEN @SortBy='PhoneNumber' and @SortMode='asc' then Identities.PhoneNumber END ASC,
					    CASE  WHEN @SortBy='PhoneNumber' and @SortMode='desc' then Identities.PhoneNumber END DESC,
						
						CASE  WHEN @SortBy='MobilePhoneNumber' and @SortMode='asc' then Identities.MobilePhoneNumber END ASC,
					    CASE  WHEN @SortBy='MobilePhoneNumber' and @SortMode='desc' then Identities.MobilePhoneNumber END DESC,
						
						CASE  WHEN @SortBy='Email' and @SortMode='asc' then Identities.Email END ASC,
					    CASE  WHEN @SortBy='Email' and @SortMode='desc' then Identities.Email END DESC,
						
						CASE  WHEN @SortBy='UserName' and @SortMode='asc' then Customers.UserName END ASC,
					    CASE  WHEN @SortBy='UserName' and @SortMode='desc' then Customers.UserName END DESC
												
				         ) AS RowNum,
						 
		       Customers.SubjectCode CustomerCode
		  FROM [CUST_Subjects] Customers
			   inner join [CUST_SubjectIdentities] Identities on Identities.SubjectId=Customers.SubjectId								   
			   inner join [COMM_Brands] Brands on Brands.BrandId=Customers.ParentSubjectBrandId
			   left join [CUST_Cities] ResCities on ResCities.CityID=Identities.CityID 
				left join [CUST_Countries] ResCountries on ResCountries.CountryID=Identities.CountryID 
			   left join [CUST_Provinces] ResProv on ResProv.ProvinceID=ResCities.ProvinceID
			   left join [CUST_Subjects] Companies on Companies.SubjectId = Customers.ParentSubjectId and Companies.SubjectTypeId = 2
			   left join [CUST_SubjectIdentities] CompanyIdentities on CompanyIdentities.SubjectId = Companies.SubjectId and CompanyIdentities.SubjectIdentityTypeId = 1
			   left join [COMM_PriceLists] PriceList_Brand on Brands.PriceListID=PriceList_Brand.PriceListID	
			   left join [COMM_PriceLists] PriceList_Customers on Customers.PriceListID=PriceList_Customers.PriceListID			   		   			   		   
		 WHERE (@CustomerTypeID is null or Identities.SubjectIdentityLegalTypeId=@CustomerTypeID)
		   AND (@CompanyID is null or Brands.OwnerSubjectID=@CompanyID)
		   AND (@BrandID is null or Customers.ParentSubjectBrandId=@BrandID)
		   AND (@UserName is null or Customers.UserName LIKE (@UserName + '%'))
		   AND (@RegisterDateMin is null or Customers.CreatedOnUtc>=@RegisterDateMin)
		   AND (@RegisterDateMax is null or Customers.CreatedOnUtc<=@RegisterDateMax)
		   AND (@FirstName is null or Identities.FirstName LIKE (@FirstName + '%'))
		   AND (@LastName is null or Identities.LastName LIKE (@LastName + '%'))
		   AND (@BusinessName is null or Identities.BusinessName LIKE (@BusinessName + '%'))
		   AND (@FiscalCode is null or Identities.FiscalCode LIKE (@FiscalCode + '%'))
		   AND (@VatNumber is null or Identities.VatNumber1  LIKE (@VatNumber + '%') or Identities.VatNumber2 LIKE (@VatNumber + '%'))
		     --AND (@CountryID is null or Identities.CountryID=@CountryID)
		   AND (@CountryCode is null or ResCountries.IsoCode = @CountryCode)
		   --AND (@ProvinceID is null or ResProv.ProvinceID=@ProvinceID)
		   AND (@ProvinceCode is null or ResProv.Code = @ProvinceCode)
		   --AND (@CityID is null or Identities.CityID=@CityID)
		   AND (@CityCode is null or ResCities.Code = @CityCode)
		   AND (@CityName is null or ResCities.NameEnglish=@CityName)
		   AND (@StreetAddress is null or Identities.StreetAddress=@StreetAddress)
		   AND (@ZipCode is null or Identities.ZipCode=@ZipCode)
		   AND (@PhoneNumber is null or Identities.PhoneNumber=@PhoneNumber)
		   AND (@MobilePhoneNumber is null or Identities.MobilePhoneNumber=@MobilePhoneNumber)
		   AND (@Email is null or Identities.Email=@Email)	   
		   AND (@PriceListID is null or Customers.PriceListID = @PriceListID)
			AND (@CustomerCode is null or Customers.SubjectCode = @CustomerCode)
		   AND (@OnlyActive = 0 OR (@OnlyActive = 1 AND Customers.StatusId = 1))
		   AND Customers.SubjectTypeId = 4 --Type Customer
		   AND Identities.SubjectIdentityTypeId=1 --only main
		)A
     WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	   AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
	   AND (@CountOnly is null or @CountOnly=0)						  
end
