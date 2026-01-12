set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaRegistry
go

declare @EsecAdminPermission int = (select PermissionID from Permissions where Description = 'ESecurityAdminPermission')

exec AddOperation 'SubConservation', 'GetServiceDeleteConfirmationCheck', @EsecAdminPermission

go

commit
go