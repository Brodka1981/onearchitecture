Use ArubaCommSys
GO

declare @HdProductCategoryId int
declare @ProductId int

select @HdProductCategoryId = ProductCategoryId from COMM_ProductCategories where ProductCategoryCode = 'HDD'
select @ProductId = ProductID From COMM_Products where ProductCode = 'PRI1021_22D'

UPDATE COMM_CatalogRules set MaxQuantity = 10 where ProductBID = @ProductId and ProductCategoryAID = @HdProductCategoryId

UPDATE COMM_ProductFeatures set Value = 10 where ProductID = @ProductId and ProductFeatureCode = 'MAX_DISK'

GO