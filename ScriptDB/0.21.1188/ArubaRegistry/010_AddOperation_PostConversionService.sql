USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION
    
    BEGIN TRY
    
		DECLARE  @ServiceName varchar(10) = 'Spid'
				,@OperationName varchar(100) = 'PostConversionService'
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
	
		COMMIT TRANSACTION
	
    END TRY
    BEGIN CATCH  
	  
		PRINT 'Error on Create Operation: ' + @OperationName
		PRINT 'Error Message: ' + ERROR_MESSAGE()
		
        ROLLBACK TRANSACTION

    END CATCH

GO
