USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'EndBlackListImportOperation')
	DROP PROCEDURE [dbo].[EndBlackListImportOperation]
GO

CREATE PROCEDURE [dbo].[EndBlackListImportOperation]
	@OperationID INT,
	@ErrorMessage NVARCHAR(MAX) = NULL
AS
BEGIN
	UPDATE [CUST_BlackList_ImportOperations]
		   SET [IsRunning] = 0
			  ,[EndDate] = GETUTCDATE()
			  ,[UpdateDate] = GETUTCDATE()
			  ,[Progress] = 100
			  ,[ErrorMessage] = @ErrorMessage
		 WHERE [OperationID] = @OperationID
END
GO

COMMIT TRAN