USE [ArubaRegistry]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

DECLARE 
@ReadCustomer int = (select PermissionID from Permissions where Description = 'ReadCustomer');

EXEC AddOperation 'CustomerCommercialContract', 'GetCustomerCommercialContractDocuments', @ReadCustomer
GO

COMMIT
GO