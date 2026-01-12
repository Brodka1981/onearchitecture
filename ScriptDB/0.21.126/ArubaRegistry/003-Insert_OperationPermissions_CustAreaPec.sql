SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@CustAreaPecAdminPermission int = (select PermissionID from Permissions where Description = 'CustAreaPecAdminPermission')

-- SUBCONSERVATION API
EXEC AddOperation 'SubConservation', 'GetSubConservationService', @CustAreaPecAdminPermission
EXEC AddOperation 'SubConservation', 'PutCancelUnpaidOrder', @CustAreaPecAdminPermission
EXEC AddOperation 'SubConservation', 'GetDocFlyPanelUrl', @CustAreaPecAdminPermission

-- SPID API
EXEC AddOperation 'Spid', 'GetSpidService', @CustAreaPecAdminPermission
EXEC AddOperation 'Spid', 'PutCancelUnpaidOrder', @CustAreaPecAdminPermission

GO

COMMIT
