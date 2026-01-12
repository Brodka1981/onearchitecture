USE ArubaRegistry
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

DECLARE
@FullControl					int = (select PermissionID from Permissions where Description = 'FullControl'),
@OperatorPermission				int = (select PermissionID from Permissions where Description = 'OperatorPermission')
	
EXEC AddOperation 'CommercialContractCommunications', 'PostContractCommunication', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContractCommunications', 'GetContractCommunications', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContractCommunications', 'GetContractCommunication', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContractCommunications', 'GetContractCommunicationLast', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContractCommunications', 'GetAnagraficaByLogin', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContractCommunications', 'PostContractCommunicationSendEmail', @FullControl, @OperatorPermission
EXEC AddOperation 'CommercialContractCommunications', 'GetCommercialContractMultiOrderItems', @FullControl, @OperatorPermission

GO

COMMIT 