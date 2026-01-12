set XACT_ABORT on
BEGIN TRANSACTION
go

USE ArubaRegistry
GO

DECLARE 
@FullControlPermission int = (select PermissionID from Permissions where Description = 'FullControl')

EXEC AddOperation 'SubConservation', 'GetSubConservationIntranetSearch', @FullControlPermission 

GO

commit
go