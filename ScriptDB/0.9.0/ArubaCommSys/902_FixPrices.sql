use ArubaCommSys
go

begin tran 
update COMM_PriceListElements set
	Price = 18
where	ProductID = (select ProductID from COMM_Products where ProductCode like 'OSW1')

update COMM_PriceListElements set
	Price = 18
where	ProductID = (select ProductID from COMM_Products where ProductCode like 'OSW3')

update COMM_PriceListElements set
	Price = 115
where	ProductID = (select ProductID from COMM_Products where ProductCode like 'OSW2')

update COMM_PriceListElements set
	Price = 115
where	ProductID = (select ProductID from COMM_Products where ProductCode like 'OSW4')


commit

