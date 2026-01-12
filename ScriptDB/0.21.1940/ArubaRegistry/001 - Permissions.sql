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
EXEC AddOperation 'OperatorMyDatacenterInfo', 'GetExpiredServices', @FullControl
EXEC AddOperation 'OperatorMyDatacenterInfo', 'GetServiceDetails', @FullControl
EXEC AddOperation 'OperatorMyDatacenterInfo', 'GetMultiorderServices', @FullControl
EXEC AddOperation 'OperatorMyDatacenterInfo', 'GetServicesToEnable', @FullControl


COMMIT
GO