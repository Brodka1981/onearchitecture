USE [ArubaCommSys]
GO
/****** Object:  StoredProcedure [dbo].[GetPriceLists]    Script Date: 02/25/2015 17:07:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceLists')
    DROP PROCEDURE dbo.[GetPriceLists]
GO

CREATE procedure [dbo].[GetPriceLists]
	
	@CompanyCode varchar(64),
	@BrandCode varchar(64),
	@Name nvarchar(50) = null,
	@CurrencyID int = null,	
	@CustomerCode varchar(64) = null,
	@CustomerUsername nvarchar(50) = null,	
	@CurrentPage int,
	@PageSize int,
	@SortBy varchar(50) = null,
	@SortMode varchar(50) = null,
	@TotRec INT = NULL OUTPUT
AS
	
Begin	
	declare @BrandID as int
	select @BrandID=max(BrandID)
	  from COMM_Brands  
	 where BrandCode=@BrandCode
	 
	declare @CompanyID as int
	select @CompanyID=max(SubjectID)
	  from CUST_Subjects 
	 where SubjectCode=@CompanyCode
	   and SubjectTypeId in (1,2)

	declare @CustomerID as int
	select @CustomerID=max(SubjectID)
	  from CUST_Subjects 
	 where SubjectCode=@CustomerCode
	   and SubjectTypeId=4
	   
	if @CustomerCode is null and @CustomerUsername is null 		
	
	SELECT A.*
	  FROM (
		Select COMM_PriceLists.*, COMM_Currencies.CurrencyCode,
		COMM_Brands.BrandCode,company.SubjectCode CompanyCode ,		
		COMM_Currencies.EnglishName CurrencyEnglishName, COMM_Brands.Name BrandName,
		COMM_PriceLists.ValidityBeginUtc as ValidityBeginUtcPriceList,
		ROW_NUMBER() OVER ( ORDER BY
									  							
				CASE  WHEN (IsNull(@SortBy, '') = '') THEN COMM_PriceLists.Name END ASC,
				
				CASE  WHEN @SortBy='Company' and @SortMode='asc' THEN companyIdentity.BusinessName END ASC,
				CASE  WHEN @SortBy='Company' and @SortMode='desc' THEN companyIdentity.BusinessName END DESC,
				
				CASE  WHEN @SortBy='PriceListName' and @SortMode='asc' THEN COMM_PriceLists.Name END ASC,
				CASE  WHEN @SortBy='PriceListName' and @SortMode='desc' THEN COMM_PriceLists.Name END DESC,
						
				CASE  WHEN @SortBy='Brand' and @SortMode='asc' THEN COMM_Brands.Name END ASC,
				CASE  WHEN @SortBy='Brand' and @SortMode='desc' THEN COMM_Brands.Name END DESC
															
									  ) AS RowNum
		FROM COMM_PriceLists
		inner join  COMM_Brands on COMM_PriceLists.BrandID = COMM_Brands.BrandID
		inner join  COMM_Currencies on COMM_PriceLists.CurrencyID = COMM_Currencies.CurrencyID
		inner join CUST_Subjects company on company.SubjectId=COMM_PriceLists.CompanyID
		inner join CUST_SubjectIdentities companyIdentity on companyIdentity.SubjectId = company.SubjectId
		Where (@CompanyID is null or COMM_PriceLists.CompanyID = @CompanyID)
		and (@BrandID is null or COMM_PriceLists.BrandID = @BrandID)
		and (@Name is null or COMM_PriceLists.Name like '%' + @Name + '%')
		and (@CurrencyID is null or COMM_PriceLists.CurrencyID = @CurrencyID)) AS A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	   AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
   						  
	else
	
	select A.* 
	from (
	SELECT B.*,
		ROW_NUMBER() OVER ( ORDER BY
			CASE  WHEN (IsNull(@SortBy, '') = '') THEN B.Name END ASC,

			CASE  WHEN @SortBy='PriceListName' and @SortMode='asc' THEN B.Name END ASC,
			CASE  WHEN @SortBy='PriceListName' and @SortMode='desc' THEN B.Name END DESC,
			
			CASE  WHEN @SortBy='Brand' and @SortMode='asc' THEN B.BrandName END ASC,
			CASE  WHEN @SortBy='Brand' and @SortMode='desc' THEN B.BrandName END DESC
		
			) AS RowNum
	  FROM (
		Select distinct COMM_PriceLists.*,COMM_Currencies.CurrencyCode,
		COMM_Brands.BrandCode,company.SubjectCode CompanyCode ,		
		COMM_Currencies.EnglishName CurrencyEnglishName, COMM_Brands.Name BrandName,
		COMM_PriceLists.ValidityBeginUtc as ValidityBeginUtcPriceList
		FROM COMM_PriceLists
		inner join  COMM_Brands on COMM_PriceLists.BrandID = COMM_Brands.BrandID
		inner join CUST_Subjects on COMM_PriceLists.PriceListID = CUST_Subjects.PriceListID	
		inner join CUST_Subjects company on company.SubjectId=COMM_PriceLists.CompanyID
		inner join COMM_Currencies on COMM_PriceLists.CurrencyID = COMM_Currencies.CurrencyID
		where (@CompanyID is null or CUST_Subjects.ParentSubjectId = @CompanyID)
		and (@CustomerID is null or CUST_Subjects.SubjectId = @CustomerID)
		and (@CustomerUsername is null or CUST_Subjects.UserName like '%' +  @CustomerUsername + '%')
		and (@CompanyID is null or COMM_PriceLists.CompanyID = @CompanyID)
		and (@BrandID is null or COMM_PriceLists.BrandID = @BrandID)
		and (@Name is null or COMM_PriceLists.Name like '%' + @Name + '%')
		and (@CurrencyID is null or COMM_PriceLists.CurrencyID = @CurrencyID)) AS B
		) AS A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
	    AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
		
		
		
	if @CustomerID is null and @CustomerUsername is null 
		Select @TotRec = COUNT(*)
		FROM COMM_PriceLists
		inner join  COMM_Brands on COMM_PriceLists.BrandID = COMM_Brands.BrandID
		inner join  COMM_Currencies on COMM_PriceLists.CurrencyID = COMM_Currencies.CurrencyID
		Where (@CompanyID is null or COMM_PriceLists.CompanyID = @CompanyID)
		and (@BrandID is null or COMM_PriceLists.BrandID = @BrandID)
		and (@Name is null or COMM_PriceLists.Name like '%' + @Name + '%')
		and (@CurrencyID is null or COMM_PriceLists.CurrencyID = @CurrencyID)
	else
	
	Select  @TotRec =  COUNT(*)
	from (
		select distinct COMM_PriceLists.PriceListID 
		FROM COMM_PriceLists
		inner join  COMM_Brands on COMM_PriceLists.BrandID = COMM_Brands.BrandID
		inner join CUST_Subjects on COMM_PriceLists.PriceListID = CUST_Subjects.PriceListID	
		inner join  COMM_Currencies on COMM_PriceLists.CurrencyID = COMM_Currencies.CurrencyID
		where (@CompanyID is null or CUST_Subjects.ParentSubjectId = @CompanyID)
		and (@CustomerID is null or CUST_Subjects.SubjectId = @CustomerID)
		and (@CustomerUsername is null or CUST_Subjects.UserName like '%' +  @CustomerUsername + '%')
		and (@CompanyID is null or COMM_PriceLists.CompanyID = @CompanyID)
		and (@BrandID is null or COMM_PriceLists.BrandID = @BrandID)
		and (@Name is null or COMM_PriceLists.Name like '%' + @Name + '%')
		and (@CurrencyID is null or COMM_PriceLists.CurrencyID = @CurrencyID)
	) AS C
	
end
