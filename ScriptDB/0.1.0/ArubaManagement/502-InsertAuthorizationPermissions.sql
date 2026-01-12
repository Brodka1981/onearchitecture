
SET XACT_ABORT ON
BEGIN TRANSACTION


	DECLARE @insertedId int
	
	IF NOT EXISTS (SELECT * FROM [AUTH_Operations] WHERE ServiceName = 'Order' AND OperationName = 'PostOrderDedicatedServers')
	BEGIN
		INSERT [AUTH_Operations] VALUES ('Order', 'PostOrderDedicatedServers')
		SET @insertedId = SCOPE_IDENTITY();
	END
	ELSE
	BEGIN
		SET @insertedId = (SELECT OperationID FROM [AUTH_Operations] WHERE ServiceName = 'Order' AND OperationName = 'PostOrderDedicatedServers')
	END
	
	IF NOT EXISTS (SELECT * FROM [AUTH_OperationAuthorizations] WHERE OperationID = @insertedId AND RoleID = 2)
	BEGIN
		INSERT [AUTH_OperationAuthorizations] VALUES (@insertedId, 2, 1)
	END
	
	IF NOT EXISTS (SELECT * FROM [AUTH_OperationAuthorizations] WHERE OperationID = @insertedId AND RoleID = 3)
	BEGIN
		INSERT [AUTH_OperationAuthorizations] VALUES (@insertedId, 3, 1)
	END
	
COMMIT
GO