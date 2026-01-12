set XACT_ABORT on
BEGIN TRANSACTION
go

use ArubaRegistry
go

declare 
@FullControl			int =1,
@OperatorPermission		int =21

EXEC AddOperation 'CommercialContract', 'GetContractDocument', @FullControl, @OperatorPermission

GO

COMMIT