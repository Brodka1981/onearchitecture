USE ArubaRegistry
GO
 
SET XACT_ABORT ON
GO

DECLARE @PermissionID INT = 0,
        @UserPermission VARCHAR(64) = 'ESecurityAdminPermission',
        @ActionName VARCHAR(64) = 'GetSpidAdminPanelLink',
        @ControllerName VARCHAR(64) = 'Spid';
 
 IF NOT EXISTS( SELECT 1 FROM [ArubaRegistry].[dbo].[Operations] WHERE OperationName = @ActionName )
  BEGIN
      SELECT @PermissionID = PermissionID 
        FROM [ArubaRegistry].[dbo].[Permissions] 
      WHERE Description = @UserPermission

      BEGIN TRANSACTION

      EXEC AddOperation @ControllerName, @ActionName , @PermissionID

      IF EXISTS( SELECT 1 FROM [ArubaRegistry].[dbo].[Operations] WHERE OperationName = @ActionName )
        BEGIN
          COMMIT TRANSACTION  
        END
      ELSE
        BEGIN
          ROLLBACK TRANSACTION
        END
  END

GO