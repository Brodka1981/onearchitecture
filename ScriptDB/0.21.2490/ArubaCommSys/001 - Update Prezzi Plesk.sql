use ArubaCommSys

declare @ProductId int 
declare @ProductCode varchar(50)
declare @PriceListCode varchar(50) = 'CLOUDDCS_CONSIP25'
declare @PriceListId int
declare @Price decimal(18,2)

select @PriceListId = PriceListId from COMM_PriceLists where PriceListCode = @PriceListCode

set @ProductId = null
set @ProductCode = 'PSKN1_C25'
set @Price = 8.81
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKN2_C25'
set @Price = 15.19
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKN3_C25'
set @Price = 39.46
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKNA1_C25'
set @Price = 4.47
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKNA2_C25'
set @Price = 22.98
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKNA3_C25'
set @Price = 10.09
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKNA4_C25'
set @Price = 4.98
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKNA5_C25'
set @Price = 11.36
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId

set @ProductId = null
set @ProductCode = 'PSKNA6_C25'
set @Price = 21.58
SELECT @ProductId = ProductId FROM COMM_Products where ProductCode=@ProductCode
update COMM_PriceListElements set Price=@Price where ProductID = @ProductId and PriceListID = @PriceListId
