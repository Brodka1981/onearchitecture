set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaRegistry
go

declare @FullControl int = (select PermissionID from Permissions where Description = 'FullControl');

exec AddOperation 'Order', 'PostESecuritySpidProcessedRenewOrder', @FullControl;

declare @OperatorPermission int = (select PermissionID from Permissions where Description = 'OperatorPermission');

exec AddOperation 'Order', 'PostESecuritySpidProcessedRenewOrder', @OperatorPermission;

declare @EsecAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission');

exec AddOperation 'Order', 'PostESecuritySpidProcessedRenewOrder', @EsecAdminPermission;

declare @ExternalSpidPermission int = (select PermissionID from Permissions where Description = 'ExternalSpidPermission');

exec AddOperation 'Order', 'PostESecuritySpidProcessedRenewOrder', @ExternalSpidPermission;

go

commit
go