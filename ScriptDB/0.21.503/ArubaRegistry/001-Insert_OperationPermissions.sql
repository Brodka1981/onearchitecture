use ArubaRegistry
go

set XACT_ABORT on
BEGIN TRANSACTION
go

DECLARE @PermissionID INT = 0;

SELECT @PermissionID = PermissionID 
  FROM [ArubaRegistry].[dbo].[Permissions] 
 WHERE Description = 'CustAreaPecAdminPermission'

exec AddOperation 'Spid', 'GetDevisuDetails', @PermissionID
go

commit
go
