USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION
    
    BEGIN TRY
    
        DECLARE @UserName varchar(64) = 'admin-sdo@aruba.it', @RoleName varchar(64) = 'Sdo';

        EXECUTE  [ArubaRegistry].[dbo].[AddUserRole] @UserName, @RoleName

		COMMIT TRANSACTION		
        
        PRINT 'Add UserRole for admin-sdo@aruba.it in Sdo'

    END TRY
    BEGIN CATCH    
        
        PRINT 'Error on insert UserRole'
        ROLLBACK TRANSACTION

    END CATCH

GO
