set XACT_ABORT on
BEGIN TRANSACTION
go

USE ArubaRegistry
GO

declare 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission')

exec AddOperation 'Office365', 'PutOffice365MicrosoftRefreshTokenUrl', @FullControl, @OperatorPermission
exec AddOperation 'Office365', 'PutOffice365CreateMicrosoftRefreshToken', @FullControl, @OperatorPermission
go

commit