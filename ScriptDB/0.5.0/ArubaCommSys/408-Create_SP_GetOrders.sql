SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrders')
    DROP PROCEDURE dbo.[GetOrders]
GO
CREATE procedure [dbo].[GetOrders]
	
        @CompanyCode varchar(64),
        @BrandCode varchar(64),
	@CustomerCode varchar(64),
	@OrderStatusID int,
	--@OrderID int,
	@Username varchar(50),
	@CurrencyCode varchar(50),
	@FirstName varchar(50),
	@LastName varchar(50),
	@BusinessName varchar(50),
	@FiscalCode varchar(50),
	@VatNumber varchar(50),
	@OrderDateUtcBegin datetime = null,
	@OrderDateUtcEnd datetime = null,
	@PaymentDateTimeUtcBegin datetime = null,
	@PaymentDateTimeUtcEnd datetime = null,
	@ProcessedDateUtcBegin datetime = null,
	@ProcessedDateUtcEnd datetime = null,
	@OrderCode varchar(64) = null,
	@CurrentPage int,
	@PageSize int,	
	@TotRec INT = NULL OUTPUT,
	@OrderPaymentStatusID int = null,
	@IncludeResidualAmount bit =0,
	@SortBy varchar(50) = null,
	@SortMode varchar(50) = null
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

	SELECT @TotRec=COUNT(*)
	  FROM [dbo].[COMM_Orders] as o
	    INNER JOIN [dbo].[COMM_Currencies] cu ON cu.[CurrencyID] = o.[CurrencyID]
		INNER JOIN [dbo].[CUST_SubjectIdentities] as cui ON cui.[SubjectId]=o.PurchaserSubjectID and cui.SubjectIdentityTypeId=1
		INNER JOIN [dbo].[CUST_Subjects] as cus ON cus.[SubjectId]=o.PurchaserSubjectID
		INNER JOIN [dbo].[CUST_Subjects] as company on o.SellerSubjectID=company.SubjectId 
		INNER JOIN [dbo].[CUST_SubjectIdentities] companyIdentity on companyIdentity.SubjectId = company.SubjectId
		INNER JOIN [dbo].[COMM_Brands] as bra On o.SellerBrandID = bra.BrandId
		LEFT JOIN [dbo].[COMM_ProductCategories] as cat ON cat.ProductCategoryID=o.MainCategoryID	
	  WHERE (@CompanyID is null or o.SellerSubjectID=@CompanyID)
	  AND (@BrandID is null or o.SellerBrandID=@BrandID)
	  AND (@CustomerID is null or o.PurchaserSubjectID=@CustomerID)
	  AND (@OrderStatusID is null or o.[StatusID]=@OrderStatusID)
	  --AND (@OrderID is null or o.[OrderID]=@OrderID)
	  AND (@CurrencyCode is null or cu.[CurrencyCode]=@CurrencyCode)
	  AND (@Username is null or cus.[UserName] LIKE '%'+@Username+'%')    
	  AND (@FirstName is null or cui.[FirstName] LIKE '%'+@FirstName+'%')
	  AND (@LastName is null or cui.[LastName] LIKE '%'+@LastName+'%')
	  AND (@BusinessName is null or cui.[BusinessName] LIKE '%'+@BusinessName+'%')
	  AND (@FiscalCode is null or cui.[FiscalCode] LIKE '%'+@FiscalCode+'%')
	  AND (@VatNumber is null or cui.[VatNumber1]  LIKE '%'+@VatNumber+'%' OR cui.[VatNumber2] LIKE '%'+@VatNumber+'%')  
	  AND (@OrderDateUtcBegin is null or @OrderDateUtcBegin <= o.[CreatedOnUtc])
	  AND (@OrderDateUtcEnd is null or @OrderDateUtcEnd >= o.[CreatedOnUtc])
	  AND (@ProcessedDateUtcBegin is null or @ProcessedDateUtcBegin <= o.[ProcessedOnUct])
	  AND (@ProcessedDateUtcEnd is null or @ProcessedDateUtcEnd >= o.[ProcessedOnUct])
	  and (@OrderCode is null or @OrderCode = o.OrderCode)
	  and (@OrderPaymentStatusID is null or @OrderPaymentStatusID =o.OrderPaymentStatusID)


	SELECT  
	--A.[OrderID]
		A.[CustomerCode]
		,A.[UserName]
		,A.[FirstName]
		,A.[LastName]
		,A.[BusinessName]
		,A.[CompanyCode]
		,A.[BrandCode]
		,A.[BrandName]
		,A.[StatusID]
		,A.[BillingStatusID]
		,A.[TotalPriceBeforeVat]
		,A.[TotalPriceWithVat]
		,A.[Description]
		,A.[MainCategoryCode]
		,CAST(0 as decimal(18,2)) as PaymentPrice
		,A.[CreatedOnUtc]
		,CAST (null as datetime) as PaidOnUtc
		,A.[ProcessedOnUct]
		,(Select COUNT(*) from
		COMM_ContractsOrders
		where OrderID = A.OrderID
		) as ContractsCount
		,A.CurrencyCode
		,A.OrderCode
		,A.OrderPaymentStatusID
		,A.ResidualAmount
		,A.CompanyPaymentConditionCode
	FROM
	(
		SELECT 
		o.[OrderID],
		  cus.SubjectCode CustomerCode
		  ,cus.[UserName]
		  ,company.SubjectCode CompanyCode
		  ,bra.BrandCode BrandCode
		  ,bra.[Name] as BrandName
		  ,o.[StatusID]
		  ,o.[BillingStatusID]
		  ,o.[TotalPriceBeforeVat]
		  ,o.[TotalPriceWithVat]
		  ,o.[Description]
		  ,cat.ProductCategoryCode as MainCategoryCode
		  ,cui.[FirstName]
		  ,cui.[LastName]
		  ,cui.[BusinessName]
		  ,cu.[CurrencyCode]
		  ,o.[CreatedOnUtc]
		  ,o.[ProcessedOnUct]
		  ,o.OrderCode
  		  ,o.OrderPaymentStatusID
		  ,dbo.getRemainingOrderAmount(o.OrderID) as ResidualAmount
		  
		  ,ROW_NUMBER() OVER ( ORDER BY
						CASE  WHEN (IsNull(@SortBy, '') = '') THEN o.[OrderID] END ASC,
						
						CASE  WHEN @SortBy='Company' and @SortMode='asc' THEN companyIdentity.BusinessName END ASC,
					    CASE  WHEN @SortBy='Company' and @SortMode='desc' THEN companyIdentity.BusinessName END DESC,
						
					    CASE  WHEN @SortBy='Brand' and @SortMode='asc' THEN bra.[Name] END ASC,
					    CASE  WHEN @SortBy='Brand' and @SortMode='desc' THEN bra.[Name] END DESC,
						
						CASE  WHEN @SortBy='OrderCode' and @SortMode='asc' THEN o.OrderCode END ASC,
					    CASE  WHEN @SortBy='OrderCode' and @SortMode='desc' THEN o.OrderCode END DESC,
						
						CASE  WHEN @SortBy='MainCategoryCode' and @SortMode='asc' THEN cat.ProductCategoryCode END ASC,
					    CASE  WHEN @SortBy='MainCategoryCode' and @SortMode='desc' THEN cat.ProductCategoryCode END DESC,
						
						CASE  WHEN @SortBy='Description' and @SortMode='asc' THEN o.[Description] END ASC,
					    CASE  WHEN @SortBy='Description' and @SortMode='desc' THEN o.[Description] END DESC,
						
						CASE  WHEN @SortBy='TotalPriceWithVat' and @SortMode='asc' THEN o.[TotalPriceWithVat] END ASC,
					    CASE  WHEN @SortBy='TotalPriceWithVat' and @SortMode='desc' THEN o.[TotalPriceWithVat] END DESC,
						
						CASE  WHEN @SortBy='InsertedOnUtc' and @SortMode='asc' THEN o.[CreatedOnUtc] END ASC,
					    CASE  WHEN @SortBy='InsertedOnUtc' and @SortMode='desc' THEN o.[CreatedOnUtc] END DESC,
						
						CASE  WHEN @SortBy='ProcessedOnUtc' and @SortMode='asc' THEN o.[ProcessedOnUct] END ASC,
					    CASE  WHEN @SortBy='ProcessedOnUtc' and @SortMode='desc' THEN o.[ProcessedOnUct] END DESC,						
						
						CASE  WHEN @SortBy='Username' and @SortMode='asc' THEN cus.[UserName] END ASC,
					    CASE  WHEN @SortBy='Username' and @SortMode='desc' THEN cus.[UserName] END DESC,						
						
						CASE  WHEN @SortBy='CustomerName' and @SortMode='asc' THEN cui.[FirstName] END ASC,
					    CASE  WHEN @SortBy='CustomerName' and @SortMode='desc' THEN cui.[FirstName] END DESC,
						
						CASE  WHEN @SortBy='CustomerSurname' and @SortMode='asc' THEN cui.[LastName] END ASC,
					    CASE  WHEN @SortBy='CustomerSurname' and @SortMode='desc' THEN cui.[LastName] END DESC,
						
						CASE  WHEN @SortBy='BusinessName' and @SortMode='asc' THEN cui.[BusinessName] END ASC,
					    CASE  WHEN @SortBy='BusinessName' and @SortMode='desc' THEN cui.[BusinessName] END DESC
						
				         ) AS RowNum
			 ,pcond.CompanyPaymentConditionCode 
	  FROM [dbo].[COMM_Orders] as o
	    INNER JOIN [dbo].[COMM_Currencies] cu ON cu.[CurrencyID] = o.[CurrencyID]
		INNER JOIN [dbo].[CUST_SubjectIdentities] as cui ON cui.[SubjectId]=o.PurchaserSubjectID and cui.SubjectIdentityTypeId=1
		INNER JOIN [dbo].[CUST_Subjects] as cus ON cus.[SubjectId]=o.PurchaserSubjectID
		INNER JOIN [dbo].[CUST_Subjects] as company on o.SellerSubjectID=company.SubjectId 
		INNER JOIN [dbo].[COMM_Brands] as bra On o.SellerBrandID = bra.BrandId
		INNER JOIN [dbo].[CUST_SubjectIdentities] companyIdentity on companyIdentity.SubjectId = company.SubjectId
		inner join dbo.COMM_CompanyPaymentConditions as pcond on o.CompanyPaymentConditionID = pcond.CompanyPaymentConditionID
		LEFT JOIN [dbo].[COMM_ProductCategories] as cat ON cat.ProductCategoryID=o.MainCategoryID	
	  WHERE (@CompanyID is null or o.SellerSubjectID=@CompanyID)
	  AND (@BrandID is null or o.SellerBrandID=@BrandID)
	  AND (@CustomerID is null or o.PurchaserSubjectID=@CustomerID)
	  AND (@OrderStatusID is null or o.[StatusID]=@OrderStatusID)
	  --AND (@OrderID is null or o.[OrderID]=@OrderID)
	  AND (@CurrencyCode is null or cu.[CurrencyCode]=@CurrencyCode)
	  AND (@Username is null or cus.[UserName] LIKE '%'+@Username+'%')    
	  AND (@FirstName is null or cui.[FirstName] LIKE '%'+@FirstName+'%')
	  AND (@LastName is null or cui.[LastName] LIKE '%'+@LastName+'%')
	  AND (@BusinessName is null or cui.[BusinessName] LIKE '%'+@BusinessName+'%')
	  AND (@FiscalCode is null or cui.[FiscalCode] LIKE '%'+@FiscalCode+'%')
	  AND (@VatNumber is null or cui.[VatNumber1]  LIKE '%'+@VatNumber+'%' OR cui.[VatNumber2] LIKE '%'+@VatNumber+'%')  
	  AND (@OrderDateUtcBegin is null or @OrderDateUtcBegin <= o.[CreatedOnUtc])
	  AND (@OrderDateUtcEnd is null or @OrderDateUtcEnd >= o.[CreatedOnUtc])
	  AND (@ProcessedDateUtcBegin is null or @ProcessedDateUtcBegin <= o.[ProcessedOnUct])
	  AND (@ProcessedDateUtcEnd is null or @ProcessedDateUtcEnd >= o.[ProcessedOnUct])
	  and (@OrderCode is null or @OrderCode = o.OrderCode)
	  and (@OrderPaymentStatusID is null or @OrderPaymentStatusID =o.OrderPaymentStatusID)
	) as A
	WHERE
		(@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))	
end



GO
COMMIT
GO
