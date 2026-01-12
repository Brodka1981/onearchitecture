USE ArubaCommSys
GO

DECLARE @LinuxInst int
DECLARE @PriceList int

select @LinuxInst = ProductID from COMM_Products where ProductCode = 'OS13_22D'
select @PriceList = PriceListID from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

update COMM_PriceListElements set PricingTypeID = 1 where ProductID = @LinuxInst and PriceListID = @PriceList
GO