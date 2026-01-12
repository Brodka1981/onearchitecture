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


-- CloudDcsServers Controller --
EXEC AddOperation 'CloudDcsServers', 'GetList', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsServers', 'GetDetail', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsServers', 'GetReverseDNS', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsServers', 'GetAvailableModels', @ReadCustomer,@WriteCustomer

EXEC AddOperation 'CloudDcsServers', 'PostReboot', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsServers', 'PostSetCustomName', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsServers', 'PostReverseDNS', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsServers', 'PostDeletePleskLicense', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsServers', 'PostSetAutoRenew', @ReadCustomer,@WriteCustomer

-- CloudDcsSwitches Controller --
EXEC AddOperation 'CloudDcsSwitches', 'GetList', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSwitches', 'GetDetail', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSwitches', 'GetAvailableModels', @ReadCustomer,@WriteCustomer

EXEC AddOperation 'CloudDcsSwitches', 'PostSetCustomName', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSwitches', 'PostSetAutoRenew', @ReadCustomer,@WriteCustomer

-- CloudDcsFirewalls Controller --
EXEC AddOperation 'CloudDcsFirewalls', 'GetList', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsFirewalls', 'GetDetail', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsFirewalls', 'GetReverseDNS', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsFirewalls', 'GetAvailableModels', @ReadCustomer,@WriteCustomer

EXEC AddOperation 'CloudDcsFirewalls', 'PostSetCustomName', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsFirewalls', 'PostReverseDNS', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsFirewalls', 'PostSetAutoRenew', @ReadCustomer,@WriteCustomer

-- CloudDcsSmartStorages Controller --
EXEC AddOperation 'CloudDcsSmartStorages', 'GetList', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'GetDetail', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'GetSmartFolders', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'GetSnapshots', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'GetServicesStatus', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'GetStatistics', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'GetAvailableModels', @ReadCustomer,@WriteCustomer


EXEC AddOperation 'CloudDcsSmartStorages', 'PostSetCustomName', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostSetPassword', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostEnableService', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostCreateSmartFolder', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostCreateSnapshot', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostCreateSnapshotTask', @ReadCustomer,@WriteCustomer

EXEC AddOperation 'CloudDcsSmartStorages', 'PostDeleteSmartFolder', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostDeleteSnapshot', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostDeleteSnapshotTask', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostEnableSnapshotTask', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostRestoreSnapshot', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSmartStorages', 'PostSetAutoRenew', @ReadCustomer,@WriteCustomer


-- CloudDcsSWAAS Controller --
EXEC AddOperation 'CloudDcsSWAAS', 'GetList', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'GetDetail', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'GetVirtualNetworks', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'GetVirtualNetworksResources', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'GetServicesWithRegions', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'GetAvailableModels', @ReadCustomer,@WriteCustomer

EXEC AddOperation 'CloudDcsSWAAS', 'PostSetCustomName', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'PostSetAutoRenew', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'PostSetVirtualNetworkFriendlyName', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'PostCreateVirtualNetwork', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'PostDeleteVirtualNetwork', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'PostCreateVirtualNetworkResource', @ReadCustomer,@WriteCustomer
EXEC AddOperation 'CloudDcsSWAAS', 'PostDeleteVirtualNetworkResource', @ReadCustomer,@WriteCustomer


COMMIT
GO