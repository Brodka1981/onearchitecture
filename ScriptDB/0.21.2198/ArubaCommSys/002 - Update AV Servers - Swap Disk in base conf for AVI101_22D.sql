Use ArubaCommSys
GO

DECLARE @OldDisk int
DECLARE @NewDisk int
DECLARE @BaseConfProd int

select @OldDisk = ProductId from COMM_Products where ProductCode = 'DI43_22D'
select @NewDisk = ProductId from COMM_Products where ProductCode = 'DI47_22D'

select @BaseConfProd = BCP.BaseConfigurationProductID
from COMM_BaseConfigurationsProducts BCP
inner join COMM_BaseConfigurations BC on BC.BaseConfigurationId = BCP.BaseConfigurationId
where BCP.ProductId = @OldDisk and BC.MainProductCode = 'AVI101_22D'

UPDATE COMM_BaseConfigurationsProducts set ProductID = @NewDisk where BaseConfigurationProductID = @BaseConfProd
GO