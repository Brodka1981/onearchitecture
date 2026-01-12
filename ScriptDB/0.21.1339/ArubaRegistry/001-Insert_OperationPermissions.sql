set XACT_ABORT on
BEGIN TRANSACTION

use ArubaRegistry

declare 
@FullControl			INT = 1,
@Common					INT = 2,
@WriteAuthentication	INT = 3,
@ReadGeneric			INT = 4,
@ReadContract			INT = 5,
@WriteContract			INT = 6,
@ReadCustomer			INT = 7,
@WriteCustomer			INT = 8,
@InsertCustomer			INT = 9,
@CustomerHints			INT = 10,
@ReadNotification		INT = 11,
@WriteNotification		INT = 12,
@Payment				INT = 13,
@ReadProduct			INT = 14,
@WriteProduct			INT = 15,
@WriteOrder				INT = 16,
@ReadOrder				INT = 17,
@ReadServiceContract	INT = 18,
@ReadDedicatedServer	INT = 19,
@Pec					INT = 20,
@ReadTermsConditions	INT = 21,
@WriteTermsConditions	INT = 22,
@OperatorPermission	    INT = 23


-- MyDatacenter Controller --
EXEC AddOperation 'MyDatacenter', 'GetCustomerModules', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'GetCustomerMyDatacenterProjects', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'GetCustomerStateByMultiOrderId', @FullControl
EXEC AddOperation 'MyDatacenter', 'GetDataCenterProjectDetail', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'GetCustomerMyDataCenterProjectsLite', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'GetCustomerMyDataCenterModulesLite', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'GetMyDatacenterFastRenewModulesDetailsByProjectId', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'GetMyDatacenterFastRenewModulesDetailsByModuleId', @ReadCustomer,@WriteCustomer

EXEC AddOperation 'MyDatacenter', 'PostSetModuleCustomName', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'PostSetModuleLinkedServers', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'PostOrderMyDatacenter', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'PostSetMyDatacenterProject', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'PostSetMyDatacenterProject', @ReadCustomer,@WriteCustomer

EXEC AddOperation 'MyDatacenter', 'IsCustomerMyDatacenterMigrated', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'DeleteMyDataCenterProject', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'DeleteMyDatacenterProjectModule', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'MyDatacenter', 'SendMyDatacenterNotificationMultiOrderActivation', @FullControl --Solo ADMIN

-- AutoRenew controller --
EXEC AddOperation 'AutoRenew', 'SetMyDatacenterAutoRenew', @ReadCustomer,@WriteCustomer,@FullControl

-- DedicatedServerSwitch controller --
EXEC AddOperation 'DedicatedServerSwitch', 'GetSwitchDetail', @ReadCustomer,@WriteCustomer

-- DedicatedServerFirewall controller --
EXEC AddOperation 'DedicatedServerFirewall', 'GetFirewallDetail', @ReadCustomer,@WriteCustomer

-- DedicatedServerCloudBackup controller --
EXEC AddOperation 'DedicatedServerCloudBackup', 'GetCloudBackupDetail', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'DedicatedServerCloudBackup', 'GetCloudBackupAccountById', @ReadCustomer,@WriteCustomer

-- CustomerDns controller --
EXEC AddOperation 'CustomerDns', 'GetMyDatacenterReverseDNS', @FullControl, @ReadCustomer, @WriteCustomer
EXEC AddOperation 'CustomerDns', 'PostMyDatacenterSetReverseDNS', @FullControl, @ReadCustomer, @WriteCustomer


EXEC AddOperation 'DedicatedServer', 'GetEnterpriseDedicatedServers', @ReadCustomer,@WriteCustomer


COMMIT
GO