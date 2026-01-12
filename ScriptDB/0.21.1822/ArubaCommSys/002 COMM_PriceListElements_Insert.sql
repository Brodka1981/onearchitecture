use ArubaCommSys
Insert Into ArubaCommSys.dbo.COMM_PriceListElements
SELECT
 	CASE 
        WHEN Price = 4.99 THEN 7.49 
        WHEN Price = 10.49 THEN 12.99
        WHEN Price = 11.99 THEN 14.99
    END AS Price
, MaxDurationPeriods
, DurationPeriods
, PeriodTypeID
, PricingTypeID
, ProductID
, StatusID
, (select PriceListId from COMM_PriceLists where PriceListCode = 'MSO365_2024' )as PriceListID
, GETUTCDATE() --CreatedOnUtc
, CreatedBy
, ModifyOnUtc
, ModifiedBy
, ModifierCallback
, ValidityBeginUtc
, ValidityEndUtc
FROM ArubaCommSys.dbo.COMM_PriceListElements
where	PriceListID = (select PriceListId from COMM_PriceLists where PriceListCode = 'MSO365_2015')
and NOT EXISTS (
    SELECT 	1 
    FROM 	COMM_PriceLists cp
    join 	ArubaCommSys.dbo.COMM_PriceListElements cpl on cp.PriceListID = cpl.PriceListID
    WHERE 	cp.PriceListCode = 'MSO365_2024'    
)