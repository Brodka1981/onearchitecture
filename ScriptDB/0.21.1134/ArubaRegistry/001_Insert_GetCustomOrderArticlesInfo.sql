use [ArubaRegistry]

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetCustomOrderProductsInfo')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'GetCustomOrderProductsInfo')
	
IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'CreateCustomOrder')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'CreateCustomOrder')

BEGIN TRANSACTION

DECLARE 
@FullControl			int = 1,
@Common					int = 2,
@WriteAuthentication	int = 3,
@ReadGeneric			int = 4,
@ReadContract			int = 5,
@WriteContract			int = 6,
@ReadCustomer			int = 7,
@WriteCustomer			int = 8,
@InsertCustomer			int = 9,
@CustomerHints			int = 10,
@ReadNotification		int = 11,
@WriteNotification		int = 12,
@Payment				int = 13,
@ReadProduct			int = 14,
@WriteProduct			int = 15,
@WriteOrder				int = 16,
@ReadOrder				int = 17,
@ReadServiceContract	int = 18,
@ReadDedicatedServer	int = 19,
@Pec					int = 20,
@ReadTermsConditions	int = 21,
@WriteTermsConditions	int = 22,
@OperatorPermission		int = 23

DECLARE @OperationID INT;

SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetCustomOrderProductsInfo')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'FiberService', 'GetCustomOrderProductsInfo', @ReadCustomer, @FullControl
	
SET @OperationID = (SELECT OperationID FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'CreateCustomOrder')
IF NOT EXISTS (SELECT * FROM [dbo].[OperationPermissions] WHERE OperationID = @OperationID)
	EXEC [dbo].AddOperation 'FiberService', 'CreateCustomOrder', @ReadCustomer, @FullControl

COMMIT