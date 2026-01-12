SET XACT_ABORT ON
BEGIN TRAN
GO

-- Roles
IF NOT EXISTS(SELECT * FROM [dbo].[AUTH_Roles] WHERE [RoleID] = 4)
BEGIN
	INSERT INTO [dbo].[AUTH_Roles] ([RoleID], [Description]) VALUES (4, N'Operator')
END
go

DECLARE @insertedId int
IF NOT EXISTS (SELECT * FROM [AUTH_Operations] WHERE ServiceName = 'Customer' AND OperationName = 'GetCustomers')
BEGIN
	INSERT [AUTH_Operations] VALUES ('Customer', 'GetCustomers')
	SET @insertedId = SCOPE_IDENTITY();
END
ELSE
BEGIN
	SET @insertedId = (SELECT OperationID FROM [AUTH_Operations] WHERE ServiceName = 'Customer' AND OperationName = 'GetCustomers')
END

IF NOT EXISTS (SELECT * FROM [AUTH_OperationAuthorizations] WHERE OperationID = @insertedId AND RoleID = 3)
BEGIN
	INSERT [AUTH_OperationAuthorizations] VALUES (@insertedId, 3, 1)
END

IF NOT EXISTS (SELECT * FROM [AUTH_OperationAuthorizations] WHERE OperationID = @insertedId AND RoleID = 4)
BEGIN
	INSERT [AUTH_OperationAuthorizations] VALUES (@insertedId, 4, 1)
END


COMMIT
GO
