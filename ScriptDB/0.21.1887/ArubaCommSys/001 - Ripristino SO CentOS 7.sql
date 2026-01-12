  USE ArubaCommSys
  GO

  --Begin Transaction 

  declare @CentOSProductCode nvarchar(20) = 'VDSOS1_22D'

  declare @CentOSProductID int = NULL
  select @CentOSProductID = ProductID from COMM_Products Where ProductCode=@CentOSProductCode


--Rimozione da PricelistElement del SO CentOS 7 della riga PricingType=3
  delete from [ArubaCommSys].[dbo].[COMM_PriceListElements] where ProductID = @CentOSProductID and PricingTypeID = 3

--Ripristino della riga di PricelistElement relativa al CentOS con PricingType=2
  update [ArubaCommSys].[dbo].[COMM_PriceListElements] 
	 set ValidityEndUtc = NULL
  where ProductID = @CentOSProductID and PricingTypeID = 2

  --Rollback
  