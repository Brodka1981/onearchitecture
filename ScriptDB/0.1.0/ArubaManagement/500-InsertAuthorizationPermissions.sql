
SET XACT_ABORT ON
BEGIN TRANSACTION
GO

	DECLARE @insertedId int
	
	IF NOT EXISTS (SELECT * FROM [AUTH_Operations] WHERE ServiceName = 'Authentication' AND OperationName = 'PostPasswordResetRequest')
	BEGIN
		INSERT [AUTH_Operations] VALUES ('Authentication', 'PostPasswordResetRequest')
		SET @insertedId = SCOPE_IDENTITY();
	END
	ELSE
	BEGIN
		SET @insertedId = (SELECT OperationID FROM [AUTH_Operations] WHERE ServiceName = 'Authentication' AND OperationName = 'PostPasswordResetRequest')
	END
	
	IF NOT EXISTS (SELECT * FROM [AUTH_OperationAuthorizations] WHERE OperationID = @insertedId AND RoleID = 2)
	BEGIN
		INSERT [AUTH_OperationAuthorizations] VALUES (@insertedId, 2, 1)
	END
	
	IF NOT EXISTS (SELECT * FROM [AUTH_OperationAuthorizations] WHERE OperationID = @insertedId AND RoleID = 3)
	BEGIN
		INSERT [AUTH_OperationAuthorizations] VALUES (@insertedId, 3, 1)
	END
	
	-----
	IF NOT EXISTS (SELECT * FROM [AUTH_Operations] WHERE ServiceName = 'Authentication' AND OperationName = 'PostChangePasswordRequest')
	BEGIN
		INSERT [AUTH_Operations] VALUES ('Authentication', 'PostChangePasswordRequest')
		SET @insertedId = SCOPE_IDENTITY();
	END
	ELSE
	BEGIN
		SET @insertedId = (SELECT OperationID FROM [AUTH_Operations] WHERE ServiceName = 'Authentication' AND OperationName = 'PostChangePasswordRequest')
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