
SET XACT_ABORT ON
BEGIN TRANSACTION
GO

	DECLARE @insertedId int
	
	IF NOT EXISTS (SELECT * FROM [AUTH_Operations] WHERE ServiceName = 'Config' AND OperationName = 'GetValidationRules')
	BEGIN
		INSERT [AUTH_Operations] VALUES ('Config', 'GetValidationRules')
		SET @insertedId = SCOPE_IDENTITY();
	END
	ELSE
	BEGIN
		SET @insertedId = (SELECT OperationID FROM [AUTH_Operations] WHERE ServiceName = 'Config' AND OperationName = 'GetValidationRules')
	END
	
	IF NOT EXISTS (SELECT * FROM [AUTH_OperationAuthorizations] WHERE OperationID = @insertedId AND RoleID = 3)
	BEGIN
		INSERT [AUTH_OperationAuthorizations] VALUES (@insertedId, 3, 1)
	END
	
COMMIT
GO