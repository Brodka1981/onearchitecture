USE [ArubaRegistry]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

DECLARE 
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

EXEC AddOperation 'VDSOpenStack', 'StartServer', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'VDSOpenStack', 'StopServer', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'VDSOpenStack', 'PowerOffServer', @ReadCustomer, @WriteCustomer
EXEC AddOperation 'VDSOpenStack', 'GetServerNetMetrics', @ReadCustomer
EXEC AddOperation 'VDSOpenStack', 'GetRemoteAccessUrl', @ReadCustomer
EXEC AddOperation 'VDSOpenStack', 'GetServerStatus', @ReadCustomer
GO

COMMIT
GO