use ArubaCommSys

declare @BaseConfigurationID int
declare @OldHdd_ProductId int
declare @NewHdd_ProductId int

select @BaseConfigurationID = BaseConfigurationID from COMM_BaseConfigurations where MainProductCode = 'PRO_STORAGE3_8_19A'
select @OldHdd_ProductId = ProductId from COMM_Products where ProductCode = 'DI7_19A'
select @NewHdd_ProductId = ProductId from COMM_Products where ProductCode = 'DI8_19A'

update COMM_BaseConfigurationsProducts set 
    ProductID = @NewHdd_ProductId
where BaseConfigurationID = @BaseConfigurationID
and ProductID = @OldHdd_ProductId
