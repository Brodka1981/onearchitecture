use ArubaCommSys
INSERT INTO COMM_PriceLists 
SELECT  
     'MSO365_2024'                 		--Code
    ,'MSO365_2024'                 		--Name
    , CurrencyID
    , BrandID
    , CompanyID
    , GETUTCDATE()                 		--CreatedOnUtc 
    , CreatedBy
    , NULL                            	--ModifyOnUtc
    , NULL                         	  	--ModifiedBy
    , DATEADD(day, 37, GETUTCDATE())  	--ValidityBeginUtc, adding 37 days to GETUTCDATE()
    , CPL.ProductCategoryID
FROM 
    COMM_PriceLists CPL
JOIN COMM_ProductCategories CPC on CPC.ProductCategoryID = CPL.ProductCategoryID 
where 
	CPL.Name = 'MSO365_2015'
AND NOT EXISTS (
    SELECT 	1 
    FROM 	COMM_PriceLists 
    WHERE 	PriceListCode = 'MSO365_2024'
)