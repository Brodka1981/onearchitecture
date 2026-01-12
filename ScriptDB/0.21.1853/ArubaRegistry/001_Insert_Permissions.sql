use ArubaRegistry 
DECLARE @PermissionID_FullControl INT = (select PermissionID  from Permissions p WHERE Description = 'FullControl' )
DECLARE @PermissionID_OperatorPermission INT = (select PermissionID  from Permissions p WHERE Description = 'OperatorPermission' )
EXEC Addoperation 'ChangeDataNoAuthOnline', 'CreateDossier',@PermissionID_FullControl, @PermissionID_OperatorPermission
EXEC Addoperation 'ChangeDataNoAuthOnline', 'GetDossier',@PermissionID_FullControl, @PermissionID_OperatorPermission
EXEC Addoperation 'ChangeDataNoAuthOnline', 'UpdateDossier',@PermissionID_FullControl, @PermissionID_OperatorPermission
EXEC Addoperation 'ChangeDataNoAuthOnline', 'DeleteDossier',@PermissionID_FullControl, @PermissionID_OperatorPermission
EXEC Addoperation 'ChangeDataNoAuthOnline', 'SetIdsTransactionStatus',@PermissionID_FullControl, @PermissionID_OperatorPermission