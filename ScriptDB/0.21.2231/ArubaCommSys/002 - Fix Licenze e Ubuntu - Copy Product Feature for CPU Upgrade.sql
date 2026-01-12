Use ArubaCommSys
GO

Declare @oldCPU int
Declare @newCPU int

select @oldCPU = ProductId from COMM_Products where ProductCode = 'CP62_22D'
select @newCPU = ProductId from COMM_Products where ProductCode = 'CP68_22D'

Insert into COMM_ProductFeatures(ProductID, ProductFeatureCode, Name, Value, UnitOfMeasurementID)
Select @newCPU, PF.ProductFeatureCode, PF.Name, PF.Value, PF.UnitOfMeasurementID from COMM_ProductFeatures PF 
where	PF.ProductID = @oldCPU
		And not exists (select 1 from COMM_ProductFeatures where ProductID = @newCPU and ProductFeatureCode = PF.ProductFeatureCode)