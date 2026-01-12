
use ArubaCommSys

--select * from [dbo].[COMM_CatalogRules]  where catalogruleid in(6721,6722,6723,6724) locked=1

DECLARE @BrandID INT;
SELECT @BrandID = BrandId FROM [dbo].[COMM_Brands] WHERE Name = 'Aruba' AND OwnerSubjectID = 1

--DECLARE @ProductCategoryID_PriceList INT
--SELECT @ProductCategoryID_PriceList = ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'DED-SRV' AND SellerSubjectID = 1 

--DECLARE @PriceListID INT;
--SELECT @PriceListID = PriceListID FROM [dbo].[COMM_PriceLists] WHERE PriceListCode = 'Default2016_A' AND BrandID = @BrandID

--declare @ProductID INT
--SELECT @ProductID = ProductID FROM [dbo].[COMM_Products] WHERE ProductCode = 'RCI1' --1358

declare @ProductCategoryAID INT
SELECT @ProductCategoryAID = ProductCategoryID FROM [dbo].COMM_ProductCategories 
	WHERE [ProductCategoryCode] = 'FLASH' 

declare @ProductCategoryBID INT


SELECT @ProductCategoryBID = ProductCategoryID FROM [dbo].COMM_ProductCategories 
	WHERE [ProductCategoryCode] = 'BASIC' --BASIC STANDARD PROFESSIONAL HOUSING

if (@BrandID IS NOT null and 
	@ProductCategoryAID IS NOT null and 
	@ProductCategoryBID IS NOT null  
	)
BEGIN
	UPDATE [dbo].[COMM_CatalogRules]
	set Locked=1 where ProductCategoryAID= @ProductCategoryAID and
			   ProductCategoryBID= @ProductCategoryBID and
			   BrandID = @BrandID and
			   CatalogRuleTypeID = 2
		  
END

SELECT @ProductCategoryBID = ProductCategoryID FROM [dbo].COMM_ProductCategories 
	WHERE [ProductCategoryCode] = 'STANDARD' --BASIC STANDARD PROFESSIONAL HOUSING

if (@BrandID IS NOT null and 
	@ProductCategoryAID IS NOT null and 
	@ProductCategoryBID IS NOT null 
	)
BEGIN
	UPDATE [dbo].[COMM_CatalogRules]
	set Locked=1 where ProductCategoryAID= @ProductCategoryAID and
			   ProductCategoryBID= @ProductCategoryBID and
			   BrandID = @BrandID and
			   CatalogRuleTypeID = 2
		  
END

SELECT @ProductCategoryBID = ProductCategoryID FROM [dbo].COMM_ProductCategories 
	WHERE [ProductCategoryCode] = 'PROFESSIONAL' --BASIC STANDARD PROFESSIONAL HOUSING

if (@BrandID IS NOT null and 
	@ProductCategoryAID IS NOT null and 
	@ProductCategoryBID IS NOT null
	)
BEGIN
	UPDATE [dbo].[COMM_CatalogRules]
	set Locked=1 where ProductCategoryAID= @ProductCategoryAID and
			   ProductCategoryBID= @ProductCategoryBID and
			   BrandID = @BrandID and
			   CatalogRuleTypeID = 2
		  
END

SELECT @ProductCategoryBID = ProductCategoryID FROM [dbo].COMM_ProductCategories 
	WHERE [ProductCategoryCode] = 'HOUSING' --BASIC STANDARD PROFESSIONAL HOUSING

if (@BrandID IS NOT null and 
	@ProductCategoryAID IS NOT null and 
	@ProductCategoryBID IS NOT null
	)
BEGIN
	UPDATE [dbo].[COMM_CatalogRules]
	set Locked=1 where ProductCategoryAID= @ProductCategoryAID and
			   ProductCategoryBID= @ProductCategoryBID and
			   BrandID = @BrandID and
			   CatalogRuleTypeID = 2
		  
END


--------remove rule
------delete [COMM_CatalogRules] 
------ where [CatalogRuleTypeID] = 3
------   and [ProductCategoryAID] = (select ProductcategoryId from COMM_ProductCategories where ProductcategoryCode = 'OS-CentOs')
------   and [ProductCategoryBID] = (select ProductcategoryId from COMM_ProductCategories where ProductcategoryCode = 'OSL')
------   and [BrandID] = @BrandID

--------rinsert OS-CentOs-OSL rule (from catalog script
 IF NOT EXISTS (
	SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_CatalogRules] 
	WHERE [CatalogRuleTypeID] = (3) 
	AND [ProductAID] IS NULL AND [ProductBID] IS NULL AND [ProductCategoryAID] = 
		(SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'OS-CentOs' AND SellerSubjectID = 1) 
	AND [ProductCategoryBID] = (SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'OSL' 
	AND SellerSubjectID = 1) AND [MinQuantity] IS NULL AND [MaxQuantity] IS NULL AND [BrandID] = @BrandID
	)
	
	
	
	
	INSERT INTO [dbo].[COMM_CatalogRules] ([ProductAID], [ProductBID], [CatalogRuleTypeID], [BrandID], [ProductCategoryAID], [ProductCategoryBID], [MinQuantity], [MaxQuantity], [ApplicabilityVerifier], [Locked]) 
	VALUES((NULL), (NULL), 3, @BrandID, 
	(SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'OS-CentOs' AND SellerSubjectID = 1), 
	(SELECT ProductCategoryID FROM [dbo].[COMM_ProductCategories] WHERE ProductCategoryCode = 'OSL' AND SellerSubjectID = 1), 
	NULL, NULL, NULL, 0
)



SELECT @ProductCategoryAID = ProductCategoryID FROM [dbo].COMM_ProductCategories WHERE [ProductCategoryCode] = 'OS-Linux' 
SELECT @ProductCategoryBID = ProductCategoryID FROM [dbo].COMM_ProductCategories WHERE [ProductCategoryCode] = 'DB-MSSQL' 

if not exists(select * from COMM_CatalogRules where ProductCategoryAID=@ProductCategoryAID and ProductCategoryBID=@ProductCategoryBID and CatalogRuleTypeID=3)
	insert into COMM_CatalogRules(CatalogRuleTypeID,BrandID,ProductCategoryAID,ProductCategoryBID,Locked)
	values (3,@BrandID,@ProductCategoryAID,@ProductCategoryBID,0)
	

--
SELECT @ProductCategoryAID = ProductCategoryID FROM [dbo].COMM_ProductCategories WHERE [ProductCategoryCode] = 'FLASH' 
SELECT @ProductCategoryBID = ProductCategoryID FROM [dbo].COMM_ProductCategories WHERE [ProductCategoryCode] = 'OFFERTE' 

if not exists(select * from COMM_CatalogRules where ProductCategoryAID=@ProductCategoryAID and ProductCategoryBID=@ProductCategoryBID and CatalogRuleTypeID=2)
	insert into COMM_CatalogRules(CatalogRuleTypeID,BrandID,	ProductCategoryAID,		ProductCategoryBID,		Locked)
	values						(2,					@BrandID,	@ProductCategoryAID,	@ProductCategoryBID,	1)