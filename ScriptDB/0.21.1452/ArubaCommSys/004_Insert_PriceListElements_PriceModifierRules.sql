USE [ArubaCommSys]


declare @PriceListID int
,@Price decimal(18,2)
,@MaxDurationPeriods int = 12
,@DurationPeriods int = 1
,@PeriodTypeID int
,@PricingTypeID int 
,@ProductID int
,@StatusID int = 1
,@CreatedBy varchar(64) = 'AMSFSD-16'
,@ProductCode varchar(50)
,@CustomModifier nvarchar(256)= 'Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers.MinCoreSqlServerModifier'
,@BrandID int 


SELECT @PeriodTypeID= [PeriodTypeID] FROM [COMM_PeriodTypes] where [Description] = 'mese/i'
select @BrandID = [BrandId]  FROM [COMM_Brands] where [BrandCode] = 'Aruba'
SELECT @PricingTypeID = [PricingTypeID] FROM [ArubaCommSys].[dbo].[COMM_PricingTypes] where [Description] =  'Primo ordine'









	DECLARE @TranName VARCHAR(20);  
SELECT @TranName = 'MyTransaction';  
  
BEGIN TRANSACTION @TranName; 
BEGIN TRY 
 
SELECT @PriceListID = [PriceListID] FROM [ArubaCommSys].[dbo].[COMM_PriceLists]  where PriceListCode = 'DCSERVICE_22D'

set @Price = 0
set @ProductCode = 'OS6_22D' --rocky linux
select @ProductID = ProductID from COMM_Products where ProductCode = @ProductCode
if not EXISTS  ( select * from COMM_PriceListElements e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin

INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
values 
(
@Price
,@MaxDurationPeriods
,@DurationPeriods
,@PeriodTypeID
,@PricingTypeID
,@ProductID
,@StatusID
,@PriceListID
,GETUTCDATE()
,@CreatedBy
,null,null,null,null,null
)

end


set @Price = 0
set @ProductCode = 'OS7_22D' --Ubuntu 22.04 LTS Server Edition 64bit
select @ProductID = ProductID from COMM_Products where ProductCode = @ProductCode
if not EXISTS  ( select * from COMM_PriceListElements e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin

INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
values 
(
@Price
,@MaxDurationPeriods
,@DurationPeriods
,@PeriodTypeID
,@PricingTypeID
,@ProductID
,@StatusID
,@PriceListID
,GETUTCDATE()
,@CreatedBy
,null,null,null,null,null
)

end


set @Price = 5.50
set @ProductCode = 'DB13_22D' --SQL Server 2022 Web
select @ProductID = ProductID from COMM_Products where ProductCode = @ProductCode
if not EXISTS  ( select * from COMM_PriceListElements e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin

INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
values 
(
@Price
,@MaxDurationPeriods
,@DurationPeriods
,@PeriodTypeID
,@PricingTypeID
,@ProductID
,@StatusID
,@PriceListID
,GETUTCDATE()
,@CreatedBy
,null,null,null,null,null
)

end

if not EXISTS  ( select * from COMM_PriceModifierRules e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin
		
INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID]
           ,[CustomerID]
           ,[PriceListID]
           ,[ProductID]
           ,[CategoryID]
           ,[ParentProductID]
           ,[ParentCategoryID]
           ,[ProvisioningParameterName]
           ,[ProvisioningParameterValueExpression]
           ,[PricingTypeID]
           ,[DiscountRate]
           ,[Price]
           ,[CustomModifier]
           ,[FromQuantity])
		   values 
		   (
		   @BrandID,null,@PriceListID, @ProductID,null,null,null,null,null,@PricingTypeID,null,@Price,@CustomModifier ,null 
		   )
end



set @Price = 86.00
set @ProductCode = 'DB14_22D' --SQL Server 2022 Standard
select @ProductID = ProductID from COMM_Products where ProductCode = @ProductCode
if not EXISTS  ( select * from COMM_PriceListElements e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin

INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
values 
(
@Price
,@MaxDurationPeriods
,@DurationPeriods
,@PeriodTypeID
,@PricingTypeID
,@ProductID
,@StatusID
,@PriceListID
,GETUTCDATE()
,@CreatedBy
,null,null,null,null,null
)

end

if not EXISTS  ( select * from COMM_PriceModifierRules e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin
		
INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID]
           ,[CustomerID]
           ,[PriceListID]
           ,[ProductID]
           ,[CategoryID]
           ,[ParentProductID]
           ,[ParentCategoryID]
           ,[ProvisioningParameterName]
           ,[ProvisioningParameterValueExpression]
           ,[PricingTypeID]
           ,[DiscountRate]
           ,[Price]
           ,[CustomModifier]
           ,[FromQuantity])
		   values 
		   (
		   @BrandID,null,@PriceListID, @ProductID,null,null,null,null,null,@PricingTypeID,null,@Price,@CustomModifier ,null 
		   )
end

set @Price = 300.00
set @ProductCode = 'DB15_22D' --SQL Server 2022 Enterprise
select @ProductID = ProductID from COMM_Products where ProductCode = @ProductCode
if not EXISTS  ( select * from COMM_PriceListElements e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin

INSERT INTO [dbo].[COMM_PriceListElements]
           ([Price]
           ,[MaxDurationPeriods]
           ,[DurationPeriods]
           ,[PeriodTypeID]
           ,[PricingTypeID]
           ,[ProductID]
           ,[StatusID]
           ,[PriceListID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifyOnUtc]
           ,[ModifiedBy]
           ,[ModifierCallback]
           ,[ValidityBeginUtc]
           ,[ValidityEndUtc])
values 
(
@Price
,@MaxDurationPeriods
,@DurationPeriods
,@PeriodTypeID
,@PricingTypeID
,@ProductID
,@StatusID
,@PriceListID
,GETUTCDATE()
,@CreatedBy
,null,null,null,null,null
)

end


if not EXISTS  ( select * from COMM_PriceModifierRules e where e.ProductID = @ProductID and e.PricingTypeID=@PricingTypeID and e.PriceListID =@PriceListID)
begin

		
INSERT INTO [dbo].[COMM_PriceModifierRules]
           ([BrandID]
           ,[CustomerID]
           ,[PriceListID]
           ,[ProductID]
           ,[CategoryID]
           ,[ParentProductID]
           ,[ParentCategoryID]
           ,[ProvisioningParameterName]
           ,[ProvisioningParameterValueExpression]
           ,[PricingTypeID]
           ,[DiscountRate]
           ,[Price]
           ,[CustomModifier]
           ,[FromQuantity])
		   values 
		   (
		   @BrandID,null,@PriceListID, @ProductID,null,null,null,null,null,@PricingTypeID,null,@Price,@CustomModifier ,null 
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