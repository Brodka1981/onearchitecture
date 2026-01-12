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


EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageDetail', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageServicesConfiguration', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageDiskInfo', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageConfiguration', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'EnableBoxStorageService', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'SetBoxStoragePassword', @ReadCustomer, @WriteCustomer

EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageDatasets', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'CreateBoxStorageDataset', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'DeleteBoxStorageDataset', @ReadCustomer, @WriteCustomer

EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageSnapshotsInfo', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageSnapshots', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'CreateBoxStorageSnapshot', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'DeleteBoxStorageSnapshot', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'RestoreBoxStorageSnapshot', @ReadCustomer, @WriteCustomer

EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageSnapshotTasks', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'CreateBoxStorageSnapshotTask', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'DeleteBoxStorageSnapshotTask', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'DedicatedServerBoxStorage', 'EnableBoxStorageSnapshotTask', @ReadCustomer, @WriteCustomer

EXEC AddOperation 'DedicatedServerBoxStorage', 'DedicatedServerBoxStorageSnaphotsInfo', @ReadCustomer, @WriteCustomer

EXEC AddOperation 'DedicatedServerBoxStorage', 'GetBoxStorageConfigurationAdmin', @FullControl
EXEC AddOperation 'DedicatedServerBoxStorage', 'EnableBoxStorageServiceAdmin', @FullControl
EXEC AddOperation 'DedicatedServerBoxStorage', 'CreateBoxStorageDatasetAdmin', @FullControl
EXEC AddOperation 'DedicatedServerBoxStorage', 'DeleteBoxStorageSnapshotAdmin', @FullControl
EXEC AddOperation 'DedicatedServerBoxStorage', 'DeleteBoxStorageSnapshotTaskAdmin', @FullControl
EXEC AddOperation 'DedicatedServerBoxStorage', 'RestoreBoxStorageSnapshotAdmin', @FullControl
EXEC AddOperation 'DedicatedServerBoxStorage', 'EnableBoxStorageSnapshotTaskAdmin', @FullControl

EXEC AddOperation 'MyDatacenter', 'SetMyDatacenterServiceOfflineAdmin', @FullControl
EXEC AddOperation 'MyDatacenter', 'SetMyDatacenterServiceDisposedAdmin', @FullControl

COMMIT
GO