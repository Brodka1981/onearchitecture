set XACT_ABORT on
BEGIN TRANSACTION
go

USE ArubaRegistry
GO

DECLARE 
@FullControlPermission int = (select PermissionID from Permissions where Description = 'FullControl')

-- DocFly API
EXEC AddOperation 'UserServiceNote', 'GetUserServiceNote', @FullControlPermission 
EXEC AddOperation 'UserServiceNote', 'GetUserServiceNotes', @FullControlPermission 
EXEC AddOperation 'UserServiceNote', 'CreateUserServiceNote', @FullControlPermission 
EXEC AddOperation 'UserServiceNote', 'UpdateUserServiceNote', @FullControlPermission 
EXEC AddOperation 'UserServiceNote', 'DeleteUserServiceNote', @FullControlPermission 

GO

commit
go
