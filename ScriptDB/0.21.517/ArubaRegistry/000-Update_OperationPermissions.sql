SET XACT_ABORT ON
BEGIN TRANSACTION
GO

USE ArubaRegistry
GO

DECLARE 
@ServiceName varchar(64) ,
@OperationName varchar(64)

SET @ServiceName='CommercialContractCommunications'

SET @OperationName ='PostCommContractCommunication'
IF EXISTS(SELECT 1 FROM Operations O  WHERE O.ServiceName = @ServiceName AND O.OperationName = @OperationName)
	UPDATE Operations SET OperationName = 'PostContractCommunication' WHERE ServiceName = @ServiceName  AND OperationName = @OperationName

SET @OperationName ='GetCommContractCommunications'
IF EXISTS(SELECT 1 FROM Operations O  WHERE O.ServiceName = @ServiceName AND O.OperationName = @OperationName)
	UPDATE Operations SET OperationName = 'GetContractCommunications' WHERE ServiceName = @ServiceName  AND OperationName = @OperationName

SET @OperationName ='GetCommunicationByCommunicationsID'
IF EXISTS(SELECT 1 FROM Operations O  WHERE O.ServiceName = @ServiceName AND O.OperationName = @OperationName)
	UPDATE Operations SET OperationName = 'GetContractCommunication' WHERE ServiceName = @ServiceName  AND OperationName = @OperationName
GO

COMMIT 


