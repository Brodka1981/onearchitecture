USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION
    
    BEGIN TRY
    
		DECLARE  @PermissionDescription varchar(64) = 'SdoPermission'
				,@RoleName varchar(64) = 'Sdo'
				,@RoleID INT = 0;

		SELECT @RoleID = RoleID
		  FROM [ArubaRegistry].[dbo].[Roles]
		 WHERE [Description] = @RoleName

        PRINT 'Find RoleID: ' + CAST(@RoleID as VARCHAR(64)) + ' on Role Sdo'
		
        EXEC [dbo].[AddRolePermission] @PermissionDescription, @RoleID 

		PRINT 'Add SdoPermission on Role Sdo'
		
        COMMIT TRANSACTION
	
    END TRY
    BEGIN CATCH  
	  
		PRINT 'Error on AddRolePermission'
        ROLLBACK TRANSACTION

    END CATCH

GO
