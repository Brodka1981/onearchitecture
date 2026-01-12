use ArubaCommSys


	
			
	DECLARE @TranName VARCHAR(20);  
SELECT @TranName = 'MyTransaction';  
  
BEGIN TRANSACTION @TranName; 
BEGIN TRY  

 IF NOT EXISTS (SELECT * FROM COMM_CatalogRules
        where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW12_22D' )	 
			and ProductBID = (select ProductID from  COMM_Products where ProductCode = 'STD2_3' ))
BEGIN      

INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
		   (
select top(1) [ProductAID]
           ,(select ProductID from  COMM_Products where ProductCode = 'STD2_3')
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked]
from 
COMM_CatalogRules
where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW12_22D') 	 
and not ProductBID is null

)
end

 IF NOT EXISTS (SELECT * FROM COMM_CatalogRules
        where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW12_22D' )	 
			and ProductBID = (select ProductID from  COMM_Products where ProductCode = 'STD3_3' ))
BEGIN   
INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
		   (
select top(1) [ProductAID]
           ,(select ProductID from  COMM_Products where ProductCode = 'STD3_3')
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked]
from 
COMM_CatalogRules
where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW12_22D' )	 
and not ProductBID is null
)
end

 IF NOT EXISTS (SELECT * FROM COMM_CatalogRules
        where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW11_22D' )	 
			and ProductBID = (select ProductID from  COMM_Products where ProductCode = 'STD2_3' ))
BEGIN   
INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
		   (
select top(1) [ProductAID]
           ,(select ProductID from  COMM_Products where ProductCode = 'STD2_3')
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked]
from 
COMM_CatalogRules
where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW11_22D') 	 
and not ProductBID is null

)
end


 IF NOT EXISTS (SELECT * FROM COMM_CatalogRules
        where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW11_22D' )	 
			and ProductBID = (select ProductID from  COMM_Products where ProductCode = 'STD3_3' ))
BEGIN  
INSERT INTO [dbo].[COMM_CatalogRules]
           ([ProductAID]
           ,[ProductBID]
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked])
		   (
select top(1) [ProductAID]
           ,(select ProductID from  COMM_Products where ProductCode = 'STD3_3')
           ,[CatalogRuleTypeID]
           ,[BrandID]
           ,[ProductCategoryAID]
           ,[ProductCategoryBID]
           ,[MinQuantity]
           ,[MaxQuantity]
           ,[ApplicabilityVerifier]
           ,[Locked]
from 
COMM_CatalogRules
where 	ProductAID = (select ProductID from  COMM_Products where ProductCode = 'SW11_22D' )	 
and not ProductBID is null
)
end


COMMIT TRANSACTION @TranName;  
END TRY  
BEGIN CATCH 

ROLLBACK TRANSACTION @TranName;  
declare @errornumm int,@erro_mess varchar(8000)
		   SELECT  @errornumm = ERROR_NUMBER(), @erro_mess = ERROR_MESSAGE()



	RAISERROR (@errornumm,-1,-1, @erro_mess);  
END CATCH 
