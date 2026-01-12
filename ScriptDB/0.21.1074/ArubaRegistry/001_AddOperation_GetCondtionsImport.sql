USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION
    
    BEGIN TRY
    
		DECLARE  @ServiceName varchar(10) = 'Spid'
				,@OperationName varchar(100) = 'GetConditionsImport'
				,@PermissionName varchar(100) = 'ExternalSpidPermission'
				,@PermissionId INT = -1;

		SELECT @PermissionId = PermissionID
		  FROM [ArubaRegistry].[dbo].[Permissions]
		 WHERE [Description] = @PermissionName


		IF NOT EXISTS ( SELECT TOP 1 1 FROM [Operations] WHERE ServiceName = @ServiceName AND OperationName = @OperationName  )
		BEGIN			

			EXEC [dbo].[AddOperation] @ServiceName, @OperationName , @PermissionId

			PRINT 'Create ' + @OperationName + ' operation and added permission'

		END

		/* For Debug
		select top 1 * from Users where UserId = 288
		select * from UserRoles where UserId = 288
		select * from Roles where RoleID = 54
		select * from RolePermissions where PermissionID = 86
		select * from Permissions where  PermissionID = 86
		select * from OperationPermissions where  PermissionID = 86
		select * from Operations where OperationID in (select OperationID from OperationPermissions where  PermissionID = 86)
		*/
		
		COMMIT TRANSACTION
	
    END TRY
    BEGIN CATCH  
	  
		PRINT 'Error on Create Operation: ' + @OperationName
        ROLLBACK TRANSACTION

    END CATCH

GO
