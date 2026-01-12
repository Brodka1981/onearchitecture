Use ArubaCommSys
GO

DECLARE @PriceListId int

select @PriceListId = PricelistId from COMM_PriceLists where PriceListCode = 'DCSERVICE_22D'

update COMM_PriceListElements set Price = 1453.0 where productid = (select productID from COMM_Products where ProductCode = 'MCIAIA110_22D') and PriceListID = @PriceListId
update COMM_PriceListElements set Price = 486.33 where productid = (select productID from COMM_Products where ProductCode = 'MCIPRA10316C_22D') and PriceListID = @PriceListId
update COMM_PriceListElements set Price = 653.0 where productid = (select productID from COMM_Products where ProductCode = 'MCIPRA104_22D') and PriceListID = @PriceListId
update COMM_PriceListElements set Price = 919.67 where productid = (select productID from COMM_Products where ProductCode = 'MCIPRA105_22D') and PriceListID = @PriceListId

update COMM_PriceListElements set Price = 218.2 where productid = (select productID from COMM_Products where ProductCode = 'FW4_22D') and PriceListID = @PriceListId
update COMM_PriceListElements set Price = 399.0 where productid = (select productID from COMM_Products where ProductCode = 'FW5_22D') and PriceListID = @PriceListId
update COMM_PriceListElements set Price = 737.0 where productid = (select productID from COMM_Products where ProductCode = 'FW6_22D') and PriceListID = @PriceListId

update COMM_Products set name = '128GB (DDR4 - ECC)' where productcode = 'RAMNV32_22D'
GO