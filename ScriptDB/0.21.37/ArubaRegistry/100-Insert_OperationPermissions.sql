SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

declare 
@FullControl int = (select PermissionID from Permissions where Description = 'FullControl'),
@OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission')

exec AddOperation 'OperatorServiceInfo', 'GetDedicatedServerInfo', @FullControl, @OperatorPermission
go

commit