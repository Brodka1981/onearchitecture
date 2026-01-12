USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'EnqueueBlackListImportOperation')
	DROP PROCEDURE [dbo].[EnqueueBlackListImportOperation]
GO

CREATE PROCEDURE [dbo].[EnqueueBlackListImportOperation]
	@ServiceUrl NVARCHAR(255),
    @ServiceUser NVARCHAR(50)
AS
BEGIN
	DECLARE @OperationID INT = NULL
	SELECT @OperationID = OperationID FROM [CUST_BlackList_ImportOperations] WHERE [ServiceUrl] = @ServiceUrl

	IF(@OperationID IS NULL)
	BEGIN
		INSERT INTO [CUST_BlackList_ImportOperations]
			   ([ServiceUrl]
			   ,[ServiceUser]
			   ,[IsRunning]
			   ,[StartDate]
			   ,[EndDate]
			   ,[UpdateDate]
			   ,[Progress]
			   ,[ErrorMessage])
		 VALUES
			   (@ServiceUrl
			   ,@ServiceUser
			   ,1
			   ,GETUTCDATE()
			   ,NULL
			   ,GETUTCDATE()
			   ,0
			   ,NULL)

		SET @OperationID = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		UPDATE [CUST_BlackList_ImportOperations]
		   SET [ServiceUser] = @ServiceUser
			  ,[IsRunning] = 1
			  ,[StartDate] = GETUTCDATE()
			  ,[EndDate] = NULL
			  ,[UpdateDate] = GETUTCDATE()
			  ,[Progress] = 0
			  ,[ErrorMessage] = NULL
		 WHERE [OperationID] = @OperationID
	END

	SELECT @OperationID
END
GO

COMMIT TRAN