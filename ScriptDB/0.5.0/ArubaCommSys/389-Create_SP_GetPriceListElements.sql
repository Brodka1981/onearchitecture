SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPriceListElements')
    DROP PROCEDURE dbo.[GetPriceListElements]
GO

CREATE procedure [dbo].[GetPriceListElements]
	
   @PriceListID int = null,
   @PriceListElementID int = null,
   @ProductTextFilter varchar(200) = null, 
   @BrandCode varchar(64) = null,
   @CustomerUsername varchar(50) = null, 
   @CurrentPage int,
   @PageSize int,
   @SortBy varchar(50) = null,
   @SortMode varchar(50) = null,
   @ValidityBeginRange datetime = null,
   @ValidityEndRange datetime = null,
   @TotRec INT = NULL OUTPUT
	
AS
	
Begin	
	
	declare @BrandID as int
	select @BrandID=max(BrandID)
	  from COMM_Brands  
	 where BrandCode=@BrandCode
	 
	--try to get customer pricelist	
	declare @custPriceListId int
	select @custPriceListId=pricelistid from CUST_Subjects where Username=@CustomerUserName


	if(@ValidityBeginRange is null)
		 set @ValidityBeginRange = getdate()
	 if(@ValidityEndRange is null)
		 set @ValidityEndRange = getdate()
	
	--the PriceListID is the brand one if a customer is provided, the @pricelistid otherwise
	if(@CustomerUserName is not null)
		 select @PriceListID=PriceListId from COMM_Brands where BrandID=@BrandID


	--main logic
	if(@CustomerUserName is not null and @custPriceListId is not null) 
	begin
		--if customer has its own pricelist, i must merge it with the brand one	
		SELECT A.*
		FROM (
			Select 
			COMM_PriceListElementsMerged.PriceListElementID, COMM_PriceListElementsMerged.Price, COMM_PriceListElementsMerged.MaxDurationPeriods 
			,COMM_PriceListElementsMerged.DurationPeriods, COMM_PriceListElementsMerged.PeriodTypeID, COMM_PriceListElementsMerged.PricingTypeID
			,COMM_PriceListElementsMerged.ProductID, COMM_PriceListElementsMerged.StatusID, COMM_PriceListElementsMerged.PriceListID
			,COMM_PriceListElementsMerged.CreatedOnUtc, COMM_PriceListElementsMerged.CreatedBy, COMM_PriceListElementsMerged.ModifyOnUtc
			,COMM_PriceListElementsMerged.ModifiedBy, COMM_PriceListElementsMerged.ModifierCallback
			,COMM_PriceListElementsMerged.ValidityBeginUtc, COMM_PriceListElementsMerged.ValidityEndUtc
					,COMM_Products.ProductCode, COMM_Products.Name ProductName
					,COMM_ProductCategories.ProductCategoryCode,	COMM_ProductCategories.Name ProductCategoryName,
					
					ROW_NUMBER() OVER ( ORDER BY
						CASE  WHEN (IsNull(@SortBy, '') = '') THEN COMM_ProductCategories.Name END ASC,
						
						CASE  WHEN @SortBy='ProductName' and @SortMode='asc' THEN COMM_Products.Name END ASC,
					    CASE  WHEN @SortBy='ProductName' and @SortMode='desc' THEN COMM_Products.Name END DESC,
						
						CASE  WHEN @SortBy='Amount' and @SortMode='asc' THEN COMM_PriceListElementsMerged.Price END ASC,
					    CASE  WHEN @SortBy='Amount' and @SortMode='desc' THEN COMM_PriceListElementsMerged.Price END DESC,
						
						CASE  WHEN @SortBy='DurationPeriods' and @SortMode='asc' THEN COMM_PriceListElementsMerged.DurationPeriods END ASC,
					    CASE  WHEN @SortBy='DurationPeriods' and @SortMode='desc' THEN COMM_PriceListElementsMerged.DurationPeriods END DESC,
						
						CASE  WHEN @SortBy='MaxDurationPeriods' and @SortMode='asc' THEN COMM_PriceListElementsMerged.MaxDurationPeriods END ASC,
					    CASE  WHEN @SortBy='MaxDurationPeriods' and @SortMode='desc' THEN COMM_PriceListElementsMerged.MaxDurationPeriods END DESC,
						
						CASE  WHEN @SortBy='ValidityBeginUtc' and @SortMode='asc' THEN COMM_PriceListElementsMerged.ValidityBeginUtc END ASC,
					    CASE  WHEN @SortBy='ValidityBeginUtc' and @SortMode='desc' THEN COMM_PriceListElementsMerged.ValidityBeginUtc END DESC,
						
						CASE  WHEN @SortBy='ValidityEndUtc' and @SortMode='asc' THEN COMM_PriceListElementsMerged.ValidityEndUtc END ASC,
					    CASE  WHEN @SortBy='ValidityEndUtc' and @SortMode='desc' THEN COMM_PriceListElementsMerged.ValidityEndUtc END DESC,
						
				        COMM_Products.Name ASC, COMM_PriceListElementsMerged.PricingTypeID ASC ) AS RowNum
					
					/*,COMM_PricingTypes.Description, COMM_PeriodTypes.Description*/
			FROM 
			(
				select 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[PriceListElementID] else bpl.[PriceListElementID] end  as [PriceListElementID], 
					CASE WHEN cpl.[Price] is not null THEN cpl.[Price] else bpl.[Price] end  as [Price], 
					CASE WHEN cpl.[MaxDurationPeriods] is not null THEN cpl.[MaxDurationPeriods] else bpl.[MaxDurationPeriods] end  as [MaxDurationPeriods], 
					CASE WHEN cpl.[DurationPeriods] is not null THEN cpl.[DurationPeriods] else bpl.[DurationPeriods] end  as [DurationPeriods], 
					CASE WHEN cpl.[PeriodTypeID] is not null THEN cpl.[PeriodTypeID] else bpl.[PeriodTypeID] end  as [PeriodTypeID], 
					CASE WHEN cpl.[PricingTypeID] is not null THEN cpl.[PricingTypeID] else bpl.[PricingTypeID] end  as [PricingTypeID], 
					CASE WHEN cpl.[ProductID] is not null THEN cpl.[ProductID] else bpl.[ProductID] end  as [ProductID], 
					CASE WHEN cpl.[StatusID] is not null THEN cpl.[StatusID] else bpl.[StatusID] end  as [StatusID], 
					CASE WHEN cpl.[PriceListID] is not null THEN cpl.[PriceListID] else bpl.[PriceListID] end  as [PriceListID], 
					CASE WHEN cpl.[CreatedOnUtc] is not null THEN cpl.[CreatedOnUtc] else bpl.[CreatedOnUtc] end  as [CreatedOnUtc], 
					CASE WHEN cpl.[CreatedBy] is not null THEN cpl.[CreatedBy] else bpl.[CreatedBy] end  as [CreatedBy], 
					CASE WHEN cpl.[ModifyOnUtc] is not null THEN cpl.[ModifyOnUtc] else bpl.[ModifyOnUtc] end  as [ModifyOnUtc], 
					CASE WHEN cpl.[ModifiedBy] is not null THEN cpl.[ModifiedBy] else bpl.[ModifiedBy] end  as [ModifiedBy], 
					CASE WHEN cpl.[ModifierCallback] is not null THEN cpl.[ModifierCallback] else bpl.[ModifierCallback] end  as [ModifierCallback],
					
					CASE WHEN cpl.[ValidityBeginUtc] is not null THEN cpl.[ValidityBeginUtc] else bpl.[ValidityBeginUtc] end  as [ValidityBeginUtc],
					CASE WHEN cpl.[ValidityEndUtc] is not null THEN cpl.[ValidityEndUtc] else bpl.[ValidityEndUtc] end  as [ValidityEndUtc]										
			   from
					(select * from COMM_PriceListElements where pricelistid=@PriceListID) bpl 
					full outer join
					(select * from COMM_PriceListElements where pricelistid=@custPriceListId) cpl on
					bpl.pricingtypeid = cpl.pricingtypeid and bpl.productid = cpl.productid 
				) COMM_PriceListElementsMerged
			/*inner join dbo.COMM_PricingTypes on COMM_PriceListElements.PricingTypeID = COMM_PricingTypes.PricingTypeID 
			inner join dbo.COMM_PeriodTypes on COMM_PriceListElements.PeriodTypeID = COMM_PeriodTypes.PeriodTypeID */
			inner join COMM_Products on COMM_PriceListElementsMerged.ProductID = COMM_Products.ProductID
			inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_Products.ProductCategoryID		
			Where 
			--(@PriceListID is null or COMM_PriceListElementsMerged.PriceListID = @PriceListID) and
			(@PriceListElementID is null or COMM_PriceListElementsMerged.PriceListElementID = @PriceListElementID)
			and (@ProductTextFilter is null or COMM_Products.ProductCode = @ProductTextFilter or COMM_Products.Name like '%' + @ProductTextFilter + '%')
			and (
					((ValidityEndUtc is not null and @ValidityBeginRange <= ValidityEndUtc) and (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc))

					OR (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc and ValidityEndUtc is null)
				)
			) as A
			WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
			AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
			


			Select  @TotRec =  COUNT(*)
			from (
				Select COMM_PriceListElementsMerged.*, COMM_Products.ProductCode, COMM_Products.Name ProductName,
				COMM_ProductCategories.ProductCategoryCode,	COMM_ProductCategories.Name ProductCategoryName
				/*,COMM_PricingTypes.Description, COMM_PeriodTypes.Description*/
				FROM 
				(
				select 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[PriceListElementID] else bpl.[PriceListElementID] end  as [PriceListElementID], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[Price] else bpl.[Price] end  as [Price], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[MaxDurationPeriods] else bpl.[MaxDurationPeriods] end  as [MaxDurationPeriods], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[DurationPeriods] else bpl.[DurationPeriods] end  as [DurationPeriods], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[PeriodTypeID] else bpl.[PeriodTypeID] end  as [PeriodTypeID], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[PricingTypeID] else bpl.[PricingTypeID] end  as [PricingTypeID], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[ProductID] else bpl.[ProductID] end  as [ProductID], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[StatusID] else bpl.[StatusID] end  as [StatusID], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[PriceListID] else bpl.[PriceListID] end  as [PriceListID], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[CreatedOnUtc] else bpl.[CreatedOnUtc] end  as [CreatedOnUtc], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[CreatedBy] else bpl.[CreatedBy] end  as [CreatedBy], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[ModifyOnUtc] else bpl.[ModifyOnUtc] end  as [ModifyOnUtc], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[ModifiedBy] else bpl.[ModifiedBy] end  as [ModifiedBy], 
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[ModifierCallback] else bpl.[ModifierCallback] end  as [ModifierCallback],
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[ValidityBeginUtc] else bpl.[ValidityBeginUtc] end  as [ValidityBeginUtc],
					CASE WHEN cpl.[PriceListElementID] is not null THEN cpl.[ValidityEndUtc] else bpl.[ValidityEndUtc] end  as [ValidityEndUtc]
			   from
					(select * from COMM_PriceListElements where pricelistid=@PriceListID) bpl 
					full outer join
					(select * from COMM_PriceListElements where pricelistid=@custPriceListId) cpl on
					bpl.pricingtypeid = cpl.pricingtypeid and bpl.productid = cpl.productid 
				) COMM_PriceListElementsMerged
				/*inner join dbo.COMM_PricingTypes on COMM_PriceListElements.PricingTypeID = COMM_PricingTypes.PricingTypeID 
				inner join dbo.COMM_PeriodTypes on COMM_PriceListElements.PeriodTypeID = COMM_PeriodTypes.PeriodTypeID */
				inner join COMM_Products on COMM_PriceListElementsMerged.ProductID = COMM_Products.ProductID
				inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_Products.ProductCategoryID	
				Where 
				--(@PriceListID is null or COMM_PriceListElementsMerged.PriceListID = @PriceListID) and
				 (@PriceListElementID is null or COMM_PriceListElementsMerged.PriceListElementID = @PriceListElementID)
				and (@ProductTextFilter is null or COMM_Products.ProductCode = @ProductTextFilter or COMM_Products.Name like '%' + @ProductTextFilter + '%')
				and (
					((ValidityEndUtc is not null and @ValidityBeginRange <= ValidityEndUtc) and (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc))

					OR (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc and ValidityEndUtc is null)
				)
			) AS C	

	end
	else
	begin
		--previous NOT merged logic. no customer passed, so PriceListId is a brand one, 
		--or you are calling the SP filtering by single pricelistid or by single pricelistelementid
		--It is used also if the SP is called by customerUsername but the customer has no PriceList
		SELECT A.*
		FROM (
			Select COMM_PriceListElements.*, COMM_Products.ProductCode, COMM_Products.Name ProductName,
					COMM_ProductCategories.ProductCategoryCode,	COMM_ProductCategories.Name ProductCategoryName,
					
					ROW_NUMBER() OVER ( ORDER BY
						CASE  WHEN (IsNull(@SortBy, '') = '') THEN COMM_ProductCategories.Name END ASC,
						
						CASE  WHEN @SortBy='ProductName' and @SortMode='asc' THEN COMM_Products.Name END ASC,
					    CASE  WHEN @SortBy='ProductName' and @SortMode='desc' THEN COMM_Products.Name END DESC,
						
						CASE  WHEN @SortBy='Amount' and @SortMode='asc' THEN COMM_PriceListElements.Price END ASC,
					    CASE  WHEN @SortBy='Amount' and @SortMode='desc' THEN COMM_PriceListElements.Price END DESC,
						
						CASE  WHEN @SortBy='DurationPeriods' and @SortMode='asc' THEN COMM_PriceListElements.DurationPeriods END ASC,
					    CASE  WHEN @SortBy='DurationPeriods' and @SortMode='desc' THEN COMM_PriceListElements.DurationPeriods END DESC,
						
						CASE  WHEN @SortBy='MaxDurationPeriods' and @SortMode='asc' THEN COMM_PriceListElements.MaxDurationPeriods END ASC,
					    CASE  WHEN @SortBy='MaxDurationPeriods' and @SortMode='desc' THEN COMM_PriceListElements.MaxDurationPeriods END DESC,
						
						CASE  WHEN @SortBy='ValidityBeginUtc' and @SortMode='asc' THEN COMM_PriceListElements.ValidityBeginUtc END ASC,
					    CASE  WHEN @SortBy='ValidityBeginUtc' and @SortMode='desc' THEN COMM_PriceListElements.ValidityBeginUtc END DESC,
						
						CASE  WHEN @SortBy='ValidityEndUtc' and @SortMode='asc' THEN COMM_PriceListElements.ValidityEndUtc END ASC,
					    CASE  WHEN @SortBy='ValidityEndUtc' and @SortMode='desc' THEN COMM_PriceListElements.ValidityEndUtc END DESC,
						
				        COMM_Products.Name ASC, COMM_PriceListElements.PricingTypeID ASC ) AS RowNum
					
					/*,COMM_PricingTypes.Description, COMM_PeriodTypes.Description*/
			FROM COMM_PriceListElements
			/*inner join dbo.COMM_PricingTypes on COMM_PriceListElements.PricingTypeID = COMM_PricingTypes.PricingTypeID 
			inner join dbo.COMM_PeriodTypes on COMM_PriceListElements.PeriodTypeID = COMM_PeriodTypes.PeriodTypeID */
			inner join COMM_Products on COMM_PriceListElements.ProductID = COMM_Products.ProductID
			inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_Products.ProductCategoryID		
			Where (@PriceListID is null or COMM_PriceListElements.PriceListID = @PriceListID)
			and (@PriceListElementID is null or COMM_PriceListElements.PriceListElementID = @PriceListElementID)
			and (@ProductTextFilter is null or COMM_Products.ProductCode = @ProductTextFilter or COMM_Products.Name like '%' + @ProductTextFilter + '%')
			and (
					((ValidityEndUtc is not null and @ValidityBeginRange <= ValidityEndUtc) and (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc))

					OR (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc and ValidityEndUtc is null)
				)
			) as A
			WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
			AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))
			
	 
	   
		Select  @TotRec =  COUNT(*)
			from (
				Select COMM_PriceListElements.*, COMM_Products.ProductCode, COMM_Products.Name ProductName,
				COMM_ProductCategories.ProductCategoryCode,	COMM_ProductCategories.Name ProductCategoryName
				/*,COMM_PricingTypes.Description, COMM_PeriodTypes.Description*/
				FROM COMM_PriceListElements
				/*inner join dbo.COMM_PricingTypes on COMM_PriceListElements.PricingTypeID = COMM_PricingTypes.PricingTypeID 
				inner join dbo.COMM_PeriodTypes on COMM_PriceListElements.PeriodTypeID = COMM_PeriodTypes.PeriodTypeID */
				inner join COMM_Products on COMM_PriceListElements.ProductID = COMM_Products.ProductID
				inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_Products.ProductCategoryID	
				Where (@PriceListID is null or COMM_PriceListElements.PriceListID = @PriceListID)
				and (@PriceListElementID is null or COMM_PriceListElements.PriceListElementID = @PriceListElementID)
				and (@ProductTextFilter is null or COMM_Products.ProductCode = @ProductTextFilter or COMM_Products.Name like '%' + @ProductTextFilter + '%')
				and (
					((ValidityEndUtc is not null and @ValidityBeginRange <= ValidityEndUtc) and (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc))

					OR (ValidityBeginUtc is not null and @ValidityEndRange >= ValidityBeginUtc and ValidityEndUtc is null)
				)
			) AS C	
	end

	
end




GO
COMMIT
GO
