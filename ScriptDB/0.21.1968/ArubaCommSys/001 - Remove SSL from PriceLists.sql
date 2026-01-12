use ArubaCommSys

declare @DateEnd datetime = GETUTCDATE()
declare @ModifiedBy varchar(50) = 'REMOVE_SSL'

update COMM_PriceListElements
set ValidityEndUtc = @DateEnd,
    ModifiedBy = @ModifiedBy
where PriceListElementID in (
	select PriceListElementID from COMM_PriceListElements
	where productId in (
	SELECT ProductID
	  FROM COMM_Products 
	  inner join COMM_ProductCategories on COMM_ProductCategories.ProductCategoryID = COMM_Products.ProductCategoryID
	 where COMM_ProductCategories.ProductCategoryCode = 'SSL'
	 )
)
