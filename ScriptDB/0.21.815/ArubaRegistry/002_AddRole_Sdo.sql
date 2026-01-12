USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION
    
    BEGIN TRY
    
        DECLARE @RoleDescription varchar(64) = 'Sdo', @IsUserDefined bit = 0, @RoleID INT = -1;

        EXECUTE  [ArubaRegistry].[dbo].[AddRole] @RoleDescription, @IsUserDefined,  @RoleID OUTPUT

        IF(@RoleID = -1)
        BEGIN
            PRINT 'Role Sdo Not Inserted'
            ROLLBACK TRANSACTION
        END
        ELSE
        BEGIN 
            PRINT 'Insert Role Sdo - RoleID: ' + CAST(@RoleID as varchar)  
            COMMIT TRANSACTION
        END

    END TRY
    BEGIN CATCH    

         PRINT 'Error on insert Role Sdo'
         ROLLBACK TRANSACTION

    END CATCH

GO
