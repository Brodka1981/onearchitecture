set XACT_ABORT on
BEGIN TRANSACTION
go

USE ArubaRegistry
GO

DECLARE 
@FullControlPermission int = (select PermissionID from Permissions where Description = 'FullControl')

-- DocFly API
EXEC AddOperation 'SubConservation', 'UpdateSubConservationServiceStatus', @FullControlPermission 

GO

commit
go