USE [ArubaRegistry]
GO

SET XACT_ABORT ON
GO

DECLARE @Today datetime = GETDATE();

DECLARE @UserName varchar(50) = 'admin-sdo@aruba.it'
, @SubjectId int = 1
, @StatusId int = 1
, @CompanyId int = 1
, @CreatedOnUtc datetime = @Today 
, @CreatedBy varchar(64) = 'system'
, @ModifyOnUtc datetime = @Today 
, @ModifiedBy varchar(64) = 'system'
, @UserDefined bit = 0
, @UserId int = -1;

BEGIN TRANSACTION
        
BEGIN TRY
    
    EXECUTE [dbo].[AddUser] 
     @UserName
    ,@SubjectId
    ,@StatusId
    ,@CompanyId
    ,@CreatedOnUtc
    ,@CreatedBy
    ,@ModifyOnUtc
    ,@ModifiedBy
    ,@UserDefined
    ,@UserId OUTPUT

    IF(@UserId = -1)
    BEGIN
        PRINT 'User admin-sdo@aruba.it Not Inserted'
        ROLLBACK TRANSACTION
    END
    ELSE
    BEGIN 
        PRINT 'Insert User admin-sdo@aruba.it - UserId: ' + CAST(@UserId as varchar)  
        COMMIT TRANSACTION
    END

END TRY
BEGIN CATCH    

    PRINT 'Error on insert User admin-sdo@aruba.it'
    ROLLBACK TRANSACTION

END CATCH





