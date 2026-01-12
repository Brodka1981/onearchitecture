USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

BEGIN TRY

    BEGIN TRANSACTION

    DECLARE @PermissionDescription varchar(64) = 'SdoPermission', @IsUserDefined bit = 0, @PermissionId INT = -1;    
    
    EXECUTE  [ArubaRegistry].[dbo].[AddPermission] @PermissionDescription , @IsUserDefined, @PermissionId OUTPUT

    IF(@PermissionId = -1)
        BEGIN
            PRINT 'Permission SdoPermission Not Inserted SdoPermission'
            ROLLBACK TRANSACTION
        END
    ELSE
        BEGIN 
            PRINT 'Insert Permission: SdoPermission - PermissionId: ' + CAST(@PermissionId as varchar)
            COMMIT TRANSACTION
        END
END TRY
BEGIN CATCH    

        PRINT 'Error on insert SdoPermission'
        ROLLBACK TRANSACTION

END CATCH

GO
