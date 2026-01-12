set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaRegistry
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

--CompanySettings
exec AddOperation 'CompanySettings', 'GetCloudCompanySettings', @FullControl 
exec AddOperation 'CompanySettings', 'PostCloudCompanySettings', @FullControl 
exec AddOperation 'CompanySettings', 'PutCloudCompanySettings', @FullControl 

EXEC AddOperation 'Order', 'PostOrderCloudRechargeCreditAdmin', @FullControl, @OperatorPermission

EXEC AddOperation 'Customer', 'GetVatNumberInfo', @FullControl, @OperatorPermission

EXEC AddOperation 'Customer', 'PutServiceOwnerData', @FullControl, @OperatorPermission
EXEC AddOperation 'Customer', 'PutServiceBillingData', @FullControl, @OperatorPermission

EXEC AddOperation 'Customer', 'PutAnagrafica', @FullControl, @OperatorPermission

EXEC AddOperation 'Customer', 'GetDefaultVATRateMOSS', @FullControl, @OperatorPermission

EXEC AddOperation 'CustomerInvoices', 'GetInvoices', @Common		
EXEC AddOperation 'CustomerInvoices', 'GetInvoiceAsPDF', @Common		
EXEC AddOperation 'CustomerInvoices', 'GetFiscalCodesAndVatNumbers', @Common		

EXEC AddOperation 'Order', 'PostRephraseOrderAdmin', @FullControl, @OperatorPermission

go

commit
go