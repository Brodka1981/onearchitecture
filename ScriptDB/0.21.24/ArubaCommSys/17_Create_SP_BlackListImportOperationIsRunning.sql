USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'BlackListImportOperationIsRunning')
	DROP PROCEDURE [dbo].[BlackListImportOperationIsRunning]
GO

CREATE PROCEDURE [dbo].[BlackListImportOperationIsRunning]
	@ServiceUrl NVARCHAR(255)
AS
BEGIN
	IF EXISTS (
		SELECT OperationID FROM [CUST_BlackList_ImportOperations] 
		WHERE [ServiceUrl] = @ServiceUrl AND [IsRunning] = 1 
		AND DATEADD(SECOND, 180, [UpdateDate]) >= GETUTCDATE()
	)
	BEGIN
	    SELECT CAST(1 AS bit) AS IsRunning
	END
	ELSE
	BEGIN
	   SELECT CAST(0 AS bit) AS IsRunning
	END
END
GO

COMMIT TRAN