set XACT_ABORT on
BEGIN TRANSACTION
go


declare @RoleID_Anonymous int = 1,
	@RoleID_Customer int = 2,
	@RoleID_CompanyAdmin int = 3,
	@RoleID_Operator int = 4,
	@RoleID_Billing int = 5,
	@RoleID_Commercial int = 6,
	@RoleID_LegalOffice int = 7,
	@RoleID_Technical int = 8,
	@RoleID_CustomerCare int = 9
		
	
--FullControl
exec AddRolePermission  'FullControl', @RoleID_Operator, @RoleID_CompanyAdmin

--Common
exec AddRolePermission  'Common', @RoleID_Anonymous, @RoleID_Customer, @RoleID_Billing
exec AddRolePermission  'Common', @RoleID_Commercial, @RoleID_LegalOffice, @RoleID_Technical, @RoleID_CustomerCare

--WriteAuthentication
exec AddRolePermission  'WriteAuthentication', @RoleID_Customer

--ReadGeneric
exec AddRolePermission  'ReadGeneric', @RoleID_Customer, @RoleID_Billing, @RoleID_Commercial, @RoleID_Technical,@RoleID_CustomerCare
						  
--ReadContract	
exec AddRolePermission  'ReadContract', @RoleID_Customer, @RoleID_Billing, @RoleID_Commercial, @RoleID_Technical,@RoleID_CustomerCare
						  
--WriteContract
exec AddRolePermission  'WriteContract', @RoleID_Billing

--ReadCustomer	
exec AddRolePermission  'ReadCustomer', @RoleID_Billing, @RoleID_Commercial, @RoleID_CustomerCare, @RoleID_Technical, @RoleID_Customer

--WriteCustomer
exec AddRolePermission  'WriteCustomer', @RoleID_Billing, @RoleID_Customer

--InsertCustomer
exec AddRolePermission  'InsertCustomer', @RoleID_Anonymous, @RoleID_Billing

--CustomerHints
exec AddRolePermission  'CustomerHints', @RoleID_Anonymous

--ReadNotification
exec AddRolePermission  'ReadNotification', @RoleID_Billing, @RoleID_Commercial, @RoleID_CustomerCare, @RoleID_Technical, @RoleID_Customer

--WriteNotification
exec AddRolePermission  'WriteNotification', @RoleID_Billing, @RoleID_Customer

--Payment
exec AddRolePermission  'Payment', @RoleID_Customer ,@RoleID_Operator

--ReadProduct
exec AddRolePermission  'ReadProduct', @RoleID_Billing, @RoleID_Commercial, @RoleID_CustomerCare, @RoleID_Technical

--WriteProduct
exec AddRolePermission  'WriteProduct', @RoleID_Billing, @RoleID_Commercial

--WriteOrder
exec AddRolePermission  'WriteOrder', @RoleID_Billing, @RoleID_Customer

--ReadOrder
exec AddRolePermission  'ReadOrder', @RoleID_Billing, @RoleID_Commercial, @RoleID_CustomerCare, @RoleID_Customer

--ReadServiceContract
exec AddRolePermission  'ReadServiceContract', @RoleID_Billing, @RoleID_Commercial, @RoleID_CustomerCare, @RoleID_Technical, @RoleID_Customer

--ReadDedicatedServer
exec AddRolePermission  'ReadDedicatedServer', @RoleID_Billing, @RoleID_Commercial, @RoleID_CustomerCare, @RoleID_Technical, @RoleID_Customer

--Pec	
exec AddRolePermission  'Pec', @RoleID_Billing, @RoleID_Commercial, @RoleID_CustomerCare, @RoleID_Technical, @RoleID_Customer

--ReadTermsConditions
exec AddRolePermission  'ReadTermsConditions', @RoleID_LegalOffice

--WriteTermsConditions
exec AddRolePermission  'WriteTermsConditions', @RoleID_LegalOffice

COMMIT