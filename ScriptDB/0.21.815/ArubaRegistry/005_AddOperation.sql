USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION
    
    BEGIN TRY
    
		DECLARE  @ServiceName varchar(64) = 'Spid'
				,@OperationName varchar(64) = 'GetServiceStatus'
				,@PermissionnName varchar(64) = 'SdoPermission'
				,@PermissionId INT = -1;

		SELECT @PermissionId = PermissionID
		  FROM [ArubaRegistry].[dbo].[Permissions]
		 WHERE [Description] = @PermissionnName

		IF NOT EXISTS ( SELECT TOP 1 1 FROM [ArubaRegistry].[dbo].[Operations] WHERE ServiceName = @ServiceName AND OperationName = @OperationName  )
		BEGIN			

			EXEC [dbo].[AddOperation] @ServiceName, @OperationName , @PermissionId

			PRINT 'Create ' + @OperationName + ' operation and added permission'

		END
		
		COMMIT TRANSACTION
	
    END TRY
    BEGIN CATCH  
	  
		PRINT 'Error on Create Operation: ' + @OperationName
        ROLLBACK TRANSACTION

    END CATCH

GO
