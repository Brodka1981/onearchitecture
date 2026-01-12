set XACT_ABORT on
BEGIN TRANSACTION
go

declare 
@FullControl			int =1,
@Common					int =2,
@WriteAuthentication	int =3,
@ReadGeneric			int =4,
@ReadContract			int =5,
@WriteContract			int =6,
@ReadCustomer			int =7,
@WriteCustomer			int =8,
@InsertCustomer			int =9,
@CustomerHints			int =10,
@ReadNotification		int =11,
@WriteNotification		int =12,
@Payment				int =13,
@ReadProduct			int =14,
@WriteProduct			int =15,
@WriteOrder				int =16,
@ReadOrder				int =17,
@ReadServiceContract	int =18,
@ReadDedicatedServer	int =19,
@Pec					int =20,
@ReadTermsConditions	int =21,
@WriteTermsConditions	int =22,
@OperatorPermission	int =23
	

exec AddOperation 'Authentication', 'PostChangePasswordRequest', @FullControl,@WriteAuthentication, @OperatorPermission
exec AddOperation 'Authentication', 'PostPasswordResetRequest', @FullControl , @InsertCustomer, @OperatorPermission
exec AddOperation 'Authentication', 'PostPasswordResetRequestOldArch', @FullControl, @InsertCustomer, @OperatorPermission
exec AddOperation 'Authentication', 'PutPasswordReset', @FullControl ,@InsertCustomer, @OperatorPermission

exec AddOperation 'Brand', 'PutBrandPriceList', @FullControl, @ReadGeneric , @OperatorPermission
exec AddOperation 'Config', 'GetValidationRules', @FullControl ,@Common , @ReadGeneric , @OperatorPermission

exec AddOperation 'Customer', 'Get', @ReadCustomer ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'GetCustomerByLogin', @ReadCustomer ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'GetCustomers', @ReadCustomer ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'GetPreferences', @ReadCustomer ,@FullControl, @OperatorPermission

exec AddOperation 'Customer', 'PostCustomer', @InsertCustomer ,@FullControl
exec AddOperation 'Customer', 'PostPreferences', @WriteCustomer ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'PutCustomer', @WriteCustomer ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'PostCustomerHintsRequest', @CustomerHints ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'PutCustomerPriceList', @WriteCustomer ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'PostUsernameRemindRequest', @CustomerHints ,@FullControl ,@Common, @OperatorPermission
exec AddOperation 'Customer', 'GetCustomerSummary', @ReadCustomer ,@FullControl, @OperatorPermission
exec AddOperation 'Customer', 'PostImportedCustomer', @FullControl, @OperatorPermission


exec AddOperation 'Order', 'GetOrders', @ReadOrder ,@FullControl, @OperatorPermission
exec AddOperation 'Order', 'GetOrder', @ReadOrder ,@FullControl, @OperatorPermission
exec AddOperation 'Order', 'GetOrderDetail', @ReadOrder ,@FullControl, @OperatorPermission
exec AddOperation 'Order', 'PostOrder', @WriteOrder ,@FullControl, @OperatorPermission
exec AddOperation 'Order', 'PutOrder', @WriteOrder 
exec AddOperation 'Order', 'PutOrderAdmin', @WriteOrder ,@FullControl, @OperatorPermission


--exec AddOperation 'Contract', 'GetContractsByFlow', @ReadContract ,@FullControl, @OperatorPermission
--exec AddOperation 'Contract', 'GetContractsByProduct', @ReadContract ,@FullControl, @OperatorPermission
--exec AddOperation 'Contract', 'GetContractSignatures', @ReadContract ,@FullControl, @OperatorPermission

exec AddOperation 'Contract', 'GetLegalContractsForOperations', @ReadContract ,@FullControl, @OperatorPermission
exec AddOperation 'Contract', 'GetLegalContractsForProducts', @ReadContract ,@FullControl, @OperatorPermission
exec AddOperation 'Contract', 'GetLegalContractSignaturesAdmin', @FullControl, @OperatorPermission

exec AddOperation 'Contract', 'PostContractSignature', @WriteContract ,@FullControl, @OperatorPermission
exec AddOperation 'Contract', 'PutContractSignature', @WriteContract ,@FullControl, @OperatorPermission

exec AddOperation 'ServiceContract', 'GetContracts', @FullControl, @ReadServiceContract , @OperatorPermission
exec AddOperation 'ServiceContract', 'GetContractDetails', @FullControl, @ReadServiceContract, @OperatorPermission


exec AddOperation 'DedicatedServer', 'GetDedicatedServers',  @FullControl, @ReadDedicatedServer   , @OperatorPermission
exec AddOperation 'DedicatedServer', 'GetHousingServers', @FullControl, @ReadDedicatedServer      , @OperatorPermission
exec AddOperation 'DedicatedServer', 'GetVirtualServers', @FullControl, @ReadDedicatedServer      , @OperatorPermission
exec AddOperation 'DedicatedServer', 'GetServerDetails', @FullControl, @ReadDedicatedServer, @OperatorPermission

exec AddOperation 'Dummy', 'Get',  @FullControl   		, @OperatorPermission
exec AddOperation 'Dummy', 'Post',  @FullControl  		, @OperatorPermission
exec AddOperation 'Dummy', 'PostCustom',  @FullControl  , @OperatorPermission

exec AddOperation 'Geography', 'GetCountries',   @FullControl ,@Common , @ReadGeneric		, @OperatorPermission

exec AddOperation 'Notifications', 'Get', @FullControl , @ReadNotification, @OperatorPermission	
exec AddOperation 'Notifications', 'PutReadNotificationEvent', @FullControl , @ReadNotification, @OperatorPermission

exec AddOperation 'Order', 'PostOrderDedicatedServers', @FullControl, @WriteOrder, @OperatorPermission
exec AddOperation 'System', 'ReloadConfigCache', @FullControl     	, @OperatorPermission
exec AddOperation 'System', 'ReloadValidationCache', @FullControl 	, @OperatorPermission
exec AddOperation 'Company', 'GetCompanies', @FullControl, @ReadGeneric 		  , @OperatorPermission	
exec AddOperation 'Brand', 'GetBrands', @FullControl, @ReadGeneric              	, @OperatorPermission

exec AddOperation 'Domain', 'GetDomainAvailability', @FullControl ,@Common  , @OperatorPermission


exec AddOperation 'ProductCategory', 'GetProductCategories', @FullControl ,@Common , @OperatorPermission

exec AddOperation 'Sales', 'GetPriceList', @ReadGeneric, @FullControl, @OperatorPermission
exec AddOperation 'Sales', 'GetPriceLists', @ReadProduct, @FullControl, @OperatorPermission

exec AddOperation 'Sales', 'PostPriceList', @WriteProduct, @FullControl, @OperatorPermission
exec AddOperation 'Sales', 'PostPriceListElement', @WriteProduct, @FullControl, @OperatorPermission
exec AddOperation 'Sales', 'PutPriceListElement',  @WriteProduct, @FullControl, @OperatorPermission
exec AddOperation 'Sales', 'PutPriceList', @WriteProduct, @FullControl, @OperatorPermission
exec AddOperation 'Sales', 'PostPriceModifierRule', @WriteProduct, @FullControl, @OperatorPermission
exec AddOperation 'Sales', 'PutPriceModifierRule', @WriteProduct, @FullControl, @OperatorPermission

exec AddOperation 'Sales', 'GetProvisioningParametersByProduct',       @FullControl, @OperatorPermission
exec AddOperation 'Sales', 'GetPriceModifierRules',  @FullControl , @OperatorPermission

exec AddOperation 'Sales', 'GetPeriodTypes', @ReadProduct, @FullControl,@Common , @OperatorPermission
exec AddOperation 'Sales', 'GetPricingTypes', @ReadProduct, @FullControl,@Common, @OperatorPermission
exec AddOperation 'Sales', 'GetCurrencies', @ReadGeneric, @FullControl,@Common, @OperatorPermission

exec AddOperation 'Sales', 'GetCatalog', @ReadGeneric, @FullControl,@Common, @OperatorPermission
exec AddOperation 'Sales', 'GetCatalogProducts', @ReadProduct, @FullControl, @OperatorPermission

exec AddOperation 'Authentication', 'GetLoggedUserInfo',  @FullControl,@Common, @OperatorPermission

exec AddOperation 'Dns', 'GetAuthoritativeDns', @FullControl,@Common, @OperatorPermission

exec AddOperation 'Pec', 'GetDomainCertifiability',  @FullControl, @Pec, @OperatorPermission
exec AddOperation 'Pec', 'GetPECMailboxAvailability',  @FullControl, @Pec, @OperatorPermission
exec AddOperation 'Pec', 'GetDomains',  @FullControl, @Pec, @OperatorPermission

--exec AddOperation 'Payment', 'GetPayPalRedirectUrl',  @Payment
--exec AddOperation 'Payment', 'GetCreditCardRedirectUrl',  @Payment
exec AddOperation 'Payment', 'GetPaymentTypeRedirectUrl',  @Payment
exec AddOperation 'Payment', 'GetCreditCards',  @Payment
exec AddOperation 'Payment', 'PostCreditCardPayment',  @Payment
exec AddOperation 'Payment', 'DeleteCreditCard',  @Payment
exec AddOperation 'Payment', 'GetPaymentTypes',  @ReadGeneric, @FullControl
exec AddOperation 'Payment', 'GetPaymentTypesAdmin',  @FullControl, @OperatorPermission

exec AddOperation 'FE', 'ExportResults',  @FullControl
exec AddOperation 'Payment', 'GetTransactionInfo', @Payment, @Common

exec AddOperation 'Payment', 'GetPayments', @Payment, @FullControl,@OperatorPermission
exec AddOperation 'Payment', 'GetPaymentDetail', @Payment, @FullControl,@OperatorPermission
exec AddOperation 'Payment', 'PostPayment', @Payment, @FullControl,@OperatorPermission

exec AddOperation 'Payment', 'GetPaymentConditions', @Payment, @FullControl, @OperatorPermission

exec AddOperation 'SSO', 'PostSsoRequest', @ReadCustomer ,@FullControl, @OperatorPermission

exec AddOperation 'Payment', 'PostPaymentFile', @Payment, @FullControl,@OperatorPermission
exec AddOperation 'Payment', 'GetPaymentFileTypes', @Payment, @FullControl,@OperatorPermission
exec AddOperation 'Payment', 'GetPaymentFiles', @Payment, @FullControl,@OperatorPermission

exec AddOperation 'ServiceContract', 'GetServiceContractsAdmin',  @FullControl, @OperatorPermission
exec AddOperation 'ServiceContract', 'GetServiceContractDetailsAdmin',  @FullControl, @OperatorPermission

exec AddOperation 'Customer', 'PostCustomerBirthDataAdmin', @FullControl, @OperatorPermission
go

commit
go