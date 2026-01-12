  Use ArubaCommSys
  GO

  DECLARE @ContractId int
  DECLARE @RelativeIndex int = 20

  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SSL_CON'

  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ProductContracts] (ContractID, ProductID, ProductCategoryID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, AvailableOptions)
  SELECT @ContractId, null, P.ProductCategoryID, @RelativeIndex, 1, 0, 0, 1 
  from [ArubaCommSys].[dbo].[COMM_ProductCategories] P 
  where P.ProductCategoryCode = 'SSL' 
		and not exists(select 1 from [ArubaCommSys].[dbo].[LEGL_ProductContracts] where ContractID = @ContractId and ProductCategoryID = P.ProductCategoryID)

  Set @RelativeIndex = @RelativeIndex + 1

  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SSL_VESS'

  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ProductContracts] (ContractID, ProductID, ProductCategoryID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, AvailableOptions)
  SELECT @ContractId, null, P.ProductCategoryID, @RelativeIndex, 1, 0, 0, 1 
  from [ArubaCommSys].[dbo].[COMM_ProductCategories] P 
  where P.ProductCategoryCode = 'SSL' 
		and not exists(select 1 from [ArubaCommSys].[dbo].[LEGL_ProductContracts] where ContractID = @ContractId and ProductCategoryID = P.ProductCategoryID)

  Set @RelativeIndex = @RelativeIndex + 1

  select @ContractId = ContractID from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = 'SSL_INFO'

  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ProductContracts] (ContractID, ProductID, ProductCategoryID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, AvailableOptions)
  SELECT @ContractId, null, P.ProductCategoryID, @RelativeIndex, 0, 0, 0, 0 
  from [ArubaCommSys].[dbo].[COMM_ProductCategories] P 
  where P.ProductCategoryCode = 'SSL' 
		and not exists(select 1 from [ArubaCommSys].[dbo].[LEGL_ProductContracts] where ContractID = @ContractId and ProductCategoryID = P.ProductCategoryID)

GO
