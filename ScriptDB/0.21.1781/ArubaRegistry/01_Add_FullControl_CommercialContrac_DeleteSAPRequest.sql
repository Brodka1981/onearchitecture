USE [ArubaRegistry]
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

DECLARE 
@FullControl			INT = 1

EXEC AddOperation 'CommercialContract', 'DeleteSAPRequest', @FullControl

GO

COMMIT
GO