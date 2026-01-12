SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

--exec DeleteUserRole USERNAME, ROLENAME
EXEC DeleteUserRole 'admin-intranet@aruba.it', 'InfrastructureAdmin'

--exec AddUserRole USERNAME, ROLENAME
EXEC AddUserRole 'admin-intranet@aruba.it', 'NotificationsReadOnly'
GO

COMMIT
GO