USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateBlackListImportOperationProgress')
	DROP PROCEDURE [dbo].[UpdateBlackListImportOperationProgress]
GO

CREATE PROCEDURE [dbo].[UpdateBlackListImportOperationProgress]
	@OperationID INT,
	@Progress INT
AS
BEGIN
	UPDATE [CUST_BlackList_ImportOperations]
		   SET [UpdateDate] = GETUTCDATE()
			  ,[Progress] = @Progress
		 WHERE [OperationID] = @OperationID
END
GO

COMMIT TRAN