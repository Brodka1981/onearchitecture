USE [ArubaCommSys]
GO

SET XACT_ABORT ON
GO

BEGIN TRANSACTION
    
    BEGIN TRY
    
        DECLARE @Today datetime = GETDATE();
        
        DECLARE
          @UserId int = 0
        , @UserName varchar(50) = 'admin-sdo@aruba.it'
        , @SubjectId int = 1
        , @StatusId int  = 1
        , @CompanyId int  = 1
        , @CreatedOnUtc datetime = @Today
        , @CreatedBy varchar(64) = 'system'
        , @ModifyOnUtc datetime = @Today
        , @ModifiedBy varchar(64) = 'system'
        , @UserDefined bit = 0;

        SELECT TOP (1) @UserId = [UserId]      
          FROM [ArubaRegistry].[dbo].[Users]
         WHERE [Username] = @Username

        EXECUTE  [ArubaCommSys].[dbo].[AddUser] 
         @UserId
        ,@UserName
        ,@SubjectId
        ,@StatusId
        ,@CompanyId
        ,@CreatedOnUtc
        ,@CreatedBy
        ,@ModifyOnUtc
        ,@ModifiedBy
        ,@UserDefined;
        
        COMMIT TRANSACTION
	
    END TRY
    BEGIN CATCH  
	  
		  PRINT 'Error on AddRolePermission admin-sdo@aruba.it'
      ROLLBACK TRANSACTION

    END CATCH

GO
