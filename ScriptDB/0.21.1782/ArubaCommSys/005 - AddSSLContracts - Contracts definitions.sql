Use ArubaCommSys
GO

DECLARE @ContractCode nvarchar(15)

Set @ContractCode = 'SSL_CON'

IF NOT EXISTS (select 1 from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = @ContractCode)
BEGIN
	insert into [ArubaCommSys].[dbo].[LEGL_Contracts] (ContractCode, CompanyID, Disabled) VALUES (@ContractCode, 1, 0)
END

Set @ContractCode = 'SSL_VESS'

IF NOT EXISTS (select 1 from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = @ContractCode)
BEGIN
	insert into [ArubaCommSys].[dbo].[LEGL_Contracts] (ContractCode, CompanyID, Disabled) VALUES (@ContractCode, 1, 0)
END

Set @ContractCode = 'SSL_INFO'

IF NOT EXISTS (select 1 from [ArubaCommSys].[dbo].[LEGL_Contracts] where ContractCode = @ContractCode)
BEGIN
	insert into [ArubaCommSys].[dbo].[LEGL_Contracts] (ContractCode, CompanyID, Disabled) VALUES (@ContractCode, 1, 0)
END
GO