USE [ArubaRegistry]


SET XACT_ABORT ON
BEGIN TRANSACTION
DECLARE 
@FullControl			INT = 1

EXEC AddOperation 'CommercialContract', 'DeleteSAPRequest', @FullControl

COMMIT
