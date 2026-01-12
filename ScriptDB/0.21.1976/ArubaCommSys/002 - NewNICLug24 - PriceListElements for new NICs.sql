USE ArubaCommSys
GO

DECLARE @NICPC nvarchar(10)
DECLARE @NICPrice decimal(18,2)
DECLARE @NICID int

DECLARE @PCCode nvarchar(20) = 'DCSERVICE_22D'
DECLARE @PROFCat int
DECLARE @STORCat int

Set @NICPC = 'NE12_22D'

select @NICID = P.ProductID
	   , @NICPrice = PLE.Price 
from COMM_Products P 
	 inner join COMM_PriceListElements PLE on PLE.ProductID = p.ProductID 
where P.ProductCode = @NICPC and PLE.PriceListID = (select PriceListId from COMM_PriceLists where PriceListCode = @PCCode)

select @PROFCat = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'PROFESSIONAL'
select @STORCat = ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'STORAGE'

insert into COMM_PriceListElements(Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy)
select @NICPrice, 12, 1, 15, 2, @NICID, 1, XYZ.PriceListID, GETUTCDATE(), 'system' 
	FROM (
		select distinct PLE.PriceListID
		from COMM_PriceLists PL 
		INNER JOIN COMM_PriceListElements PLE on PLE.PriceListID = PL.PriceListID
		where PLE.ProductID in (select distinct ProductID from COMM_Products where ProductCategoryID in (@PROFCat, @STORCat)) 
	) XYZ
WHERE NOT EXISTS(select 1 from COMM_PriceListElements where ProductID = @NICID and PriceListID = XYZ.PriceListID)

Set @NICPC = 'NE13_22D'

select @NICID = P.ProductID
	   , @NICPrice = PLE.Price 
from COMM_Products P 
	 inner join COMM_PriceListElements PLE on PLE.ProductID = p.ProductID 
where P.ProductCode = @NICPC and PLE.PriceListID = (select PriceListId from COMM_PriceLists where PriceListCode = @PCCode)

insert into COMM_PriceListElements(Price, MaxDurationPeriods, DurationPeriods, PeriodTypeID, PricingTypeID, ProductID, StatusID, PriceListID, CreatedOnUtc, CreatedBy)
select @NICPrice, 12, 1, 15, 2, @NICID, 1, XYZ.PriceListID, GETUTCDATE(), 'system' 
	FROM (
		select distinct PLE.PriceListID
		from COMM_PriceLists PL 
		INNER JOIN COMM_PriceListElements PLE on PLE.PriceListID = PL.PriceListID
		where PLE.ProductID in (select distinct ProductID from COMM_Products where ProductCategoryID in (@PROFCat, @STORCat)) 
	) XYZ
WHERE NOT EXISTS(select 1 from COMM_PriceListElements where ProductID = @NICID and PriceListID = XYZ.PriceListID)
GO
