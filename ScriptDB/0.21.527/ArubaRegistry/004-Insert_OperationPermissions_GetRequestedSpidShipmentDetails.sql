use ArubaRegistry
go

set XACT_ABORT on
BEGIN TRANSACTION
go

DECLARE @PermissionID INT = 0;

SELECT @PermissionID = PermissionID 
  FROM [ArubaRegistry].[dbo].[Permissions] 
 WHERE Description = 'ESecurityAdminPermission'

exec AddOperation 'Spid', 'GetRequestedSpidShipmentDetails', @PermissionID
go

commit
go