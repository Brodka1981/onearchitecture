use ArubaCommSys
go

declare @vl_price as decimal(18,2)
declare @vl_prodcode as nvarchar(50)

--2096	Windows Remote Desktop Services Licenses, 5 users
set @vl_price = 38.75
set @vl_prodcode = 'OSL1'


update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--2097	Windows Remote Desktop Services Licenses, 10 users
set @vl_price = 77.50
set @vl_prodcode = 'OSL2'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--2098	Windows Remote Desktop Services Licenses, 20 users
set @vl_price = 155
set @vl_prodcode = 'OSL3'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--2099	Windows Remote Desktop Services Licenses, 50 users
set @vl_price = 387.50
set @vl_prodcode = 'OSL4'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--2025	Windows Server 2012 R2 Datacenter 64bit
set @vl_price = 160
set @vl_prodcode = 'OSW4'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--4793	Windows Server 2012 R2 Datacenter 64bit
set @vl_price = 160
set @vl_prodcode = 'OSW2_19A'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--4279	Windows Server 2016 Datacenter 64bit
set @vl_price = 20
set @vl_prodcode = 'OSC2'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--4795	Windows Server 2016 Datacenter 64bit
set @vl_price = 20
set @vl_prodcode = 'OSW4_19A'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--4627	Windows Server 2019 Datacenter 64bit
set @vl_price = 20
set @vl_prodcode = 'OSW7'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--4797	Windows Server 2019 Datacenter 64bit
set @vl_price = 20
set @vl_prodcode = 'OSW6_19A'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)


--5578	Windows Server 2022 Datacenter 64bit
set @vl_price = 20
set @vl_prodcode = 'OSW9'

update COMM_PriceListElements
set Price=@vl_price
where ProductId = (select ProductId from COMM_Products where ProductCode=@vl_prodcode)
