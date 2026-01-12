set XACT_ABORT on
BEGIN TRANSACTION
go

USE ArubaCommsys
GO


Declare @Pricelistcode as Varchar(100)
Declare @PricelistcodeOld as Varchar(100)
set @Pricelistcode='default2015_C'
set @PricelistcodeOld='default2015_B'

Declare @PriceListID as Int
Declare @PriceListIDOld as Int

select @PriceListID=PriceListID from comm_pricelists where Pricelistcode=@Pricelistcode and BrandId=2 and companyid=1
select @PriceListIDOld=PriceListID from comm_pricelists where Pricelistcode=@PricelistcodeOld and BrandId=2 and companyid=1

if not exists (select * from COMM_PriceListElements where PriceListID=@PriceListID AND [ProductID] in 
				(select productid from comm_products where productcode like 'MSO365%'))
BEGIN

	INSERT INTO [COMM_PriceListElements]([Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],[PriceListID],[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc])
							select   [Price],[MaxDurationPeriods],[DurationPeriods],[PeriodTypeID],[PricingTypeID],[ProductID],[StatusID],@PriceListID as PriceListID,[CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[ModifierCallback],[ValidityBeginUtc],[ValidityEndUtc] 
							from dbo.COMM_PriceListElements
							where PriceListID=@PriceListIDOld AND [ProductID] in 
								(select productid from comm_products where productcode like 'MSO365%')

END





-------Update prices
----UPDATE [COMM_PriceListElements] set [Price] = 3.37 	where PriceListID=@PriceListID AND [ProductID] in 
----					(select productid from comm_products where productcode like 'MSO365-ESS')

----UPDATE [COMM_PriceListElements] set [Price] = 8.44 	where PriceListID=@PriceListID AND [ProductID] in 
----					(select productid from comm_products where productcode like 'MSO365-PRE')



commit