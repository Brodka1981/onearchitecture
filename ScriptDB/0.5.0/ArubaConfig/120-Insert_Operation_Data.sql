
---- NB. This is obsolete, is left only to check if the new system to manage the operation authorizations 
---- is equivalent to the old system



--set XACT_ABORT on
--begin tran
--go


--declare @RoleID_Anonymous int = 1,
--	@RoleID_Customer int = 2,
--	@RoleID_CompanyAdmin int = 3,
--	@RoleID_Operator int = 4
	

--exec AddOrUpdateOperation 'Authentication', 'PostChangePasswordRequest', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Authentication', 'PostPasswordResetRequest', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Authentication', 'PostPasswordResetRequestOldArch', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Authentication', 'PutPasswordReset', @RoleID_Customer, @RoleID_CompanyAdmin

--exec AddOrUpdateOperation 'Brand', 'PutBrandPriceList', @RoleID_Customer, @RoleID_CompanyAdmin

--exec AddOrUpdateOperation 'Config', 'GetValidationRules', @RoleID_CompanyAdmin, @RoleID_Anonymous, @RoleID_Customer

--exec AddOrUpdateOperation 'Contract', 'GetContractsByFlow', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Contract', 'GetContractsByProduct', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Contract', 'GetContractSignatures', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Contract', 'PostContractSignature', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Contract', 'PutContractSignature', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'ServiceContract', 'GetContracts', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'ServiceContract', 'GetContractDetails', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Customer', 'Get', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Customer', 'GetCustomerByLogin', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'GetCustomers', @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Customer', 'GetPreferences', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'PostCustomer', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'PostPreferences', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'PutCustomer', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'PostCustomerHintsRequest', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'PutCustomerPriceList', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'PutCustomerPriceList', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Customer', 'PostUsernameRemindRequest', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Anonymous, @RoleID_Operator 

--exec AddOrUpdateOperation 'DedicatedServer', 'GetDedicatedServers', @RoleID_Customer, @RoleID_CompanyAdmin   	
--exec AddOrUpdateOperation 'DedicatedServer', 'GetHousingServers', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'DedicatedServer', 'GetVirtualServers', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Dummy', 'Get', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Dummy', 'Post', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Dummy', 'PostCustom', @RoleID_Customer, @RoleID_CompanyAdmin

--exec AddOrUpdateOperation 'Geography', 'GetCountries', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator, @RoleID_Anonymous

--exec AddOrUpdateOperation 'Notifications', 'Get', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Notifications', 'PutReadNotificationEvent', @RoleID_Customer, @RoleID_CompanyAdmin

--exec AddOrUpdateOperation 'Order', 'PostOrderDedicatedServers', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'System', 'ReloadConfigCache', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'System', 'ReloadValidationCache', @RoleID_Customer, @RoleID_CompanyAdmin
--exec AddOrUpdateOperation 'Company', 'GetCompanies', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Brand', 'GetBrands', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Domain', 'GetDomainAvailability', @RoleID_Anonymous, @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Order', 'GetOrders', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Order', 'GetOrder', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Order', 'GetOrderDetail', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'ProductCategory', 'GetProductCategories', @RoleID_Anonymous, @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Sales', 'GetPriceList', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'GetPriceLists', @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Sales', 'PostPriceList', @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'PostPriceListElement', @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'PutPriceListElement',  @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'PutPriceList', @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'PostPriceModifierRule', @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'PutPriceModifierRule', @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Order', 'PostOrder', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Order', 'PutOrder', @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'GetPeriodTypes', @RoleID_Anonymous, @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'GetPricingTypes', @RoleID_Anonymous, @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Sales', 'GetCurrencies', @RoleID_Anonymous, @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Sales', 'GetCatalog', @RoleID_Anonymous, @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Authentication', 'GetLoggedUserInfo',  @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Dns', 'GetAuthoritativeDns',  @RoleID_Anonymous, @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Pec', 'GetDomainCertifiability',  @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Pec', 'GetPECMailboxAvailability',  @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator
--exec AddOrUpdateOperation 'Pec', 'GetDomains',  @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator

--exec AddOrUpdateOperation 'Payment', 'GetPayPalRedirectUrl',  @RoleID_Customer
--exec AddOrUpdateOperation 'Payment', 'GetCreditCardRedirectUrl',  @RoleID_Customer
--exec AddOrUpdateOperation 'Payment', 'GetCreditCards',  @RoleID_Customer
--exec AddOrUpdateOperation 'Payment', 'PostCreditCardPayment',  @RoleID_Customer
--exec AddOrUpdateOperation 'Payment', 'DeleteCreditCard',  @RoleID_Customer
--exec AddOrUpdateOperation 'Payment', 'GetPaymentTypes',  @RoleID_Customer, @RoleID_CompanyAdmin, @RoleID_Operator


--go

--commit