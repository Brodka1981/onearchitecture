use ArubaCommSys


declare @CPUProductId int
declare @CPUProductCode  varchar(50)
set @CPUProductCode = 'CPNV5_15A'

begin tran

select @CPUProductId = ProductID from COMM_Products where ProductCode = @CPUProductCode
update COMM_ProductFeatures set Value = 8 where ProductID = @CPUProductId and ProductFeatureCode = 'NUM_CORE'

commit